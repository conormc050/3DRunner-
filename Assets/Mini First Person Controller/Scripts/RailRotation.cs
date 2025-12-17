using UnityEngine;

public class RailRotation : MonoBehaviour
{
private Rigidbody rb;
    public bool isGrinding = false;
    public float jumpForce = 5f;

    void Start()
{
    rb = GetComponent<Rigidbody>();
}

void Update()
{
    if (isGrinding && Input.GetKeyDown(KeyCode.Space))
    {
        DetachFromRail();
    }
}

void DetachFromRail()
{
    isGrinding = false;

     rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

    ResetCharacterRotation();
}

void ResetCharacterRotation()
{
    rb.angularVelocity = Vector3.zero;
    rb.rotation = Quaternion.identity;
    transform.rotation = Quaternion.identity;

    Debug.Log("Rotation reset after detaching from rail");
}


private void OnTriggerExit(Collider other)
{
    if (LayerMask.LayerToName(other.gameObject.layer) == "Rail")
    {
        isGrinding = false;
        Debug.Log("Detached from rail (trigger exit)");
        ResetCharacterRotation();
    }
}
}