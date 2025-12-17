using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRailGrind : MonoBehaviour
{
    [Header("Rail Grind Settings")]
    public float grindSpeed = 10f;
    public float attachDistance = 2f;
    public LayerMask railLayer;
    public float jumpForce = 5f;

    public Rigidbody rb;
    private Rail currentRail;
    private float railT;
    private bool isGrinding;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isGrinding)
        {
            MoveAlongRail();

            if (Input.GetButtonDown("Jump"))
                DetachFromRail(true);
        }
        else
        {
            TryAttachToRail();
        }
    }

    void TryAttachToRail()
    {

        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, out RaycastHit hit, attachDistance, railLayer))
        {
            Rail rail = hit.collider.GetComponentInParent<Rail>();
            if (rail != null)
            {
                Vector3 closestPoint;
                float t = rail.GetClosestT(hit.point, out closestPoint);
                AttachToRail(rail, t);
            }
        }
    }

    void AttachToRail(Rail rail, float t)
    {
        currentRail = rail;
        railT = t;
        isGrinding = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

        // Snap to rail position and orientation
        transform.position = rail.GetPosition(t);
        transform.forward = rail.GetTangent(t);
    }

    void MoveAlongRail()
    {
        if (currentRail == null) return;

        railT += (grindSpeed / 100f) * Time.deltaTime;
        // End of rail check
        if (railT >= 1f)
        {
            DetachFromRail(false);
            return;
        }

        // Update position and direction
        Vector3 pos = currentRail.GetPosition(railT);
        Vector3 tangent = currentRail.GetTangent(railT);

        transform.position = pos;
        transform.forward = Vector3.Lerp(transform.forward, tangent, Time.deltaTime * 10f);
    }
    
    void ResetRotation()
    {
        rb.rotation = Quaternion.identity;

        transform.rotation = Quaternion.identity;
    }


    void DetachFromRail(bool jump)
    {
        isGrinding = false;
        rb.useGravity = true;

        Vector3 tangent = currentRail.GetTangent(railT);
        rb.linearVelocity = tangent * grindSpeed * 0.75f;

        if (jump)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            ResetRotation();

        currentRail = null;

    }

    void OnDrawGizmosSelected()
    {
        if (isGrinding && currentRail != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(currentRail.GetPosition(railT), 0.1f);
        }
    }
    
}
