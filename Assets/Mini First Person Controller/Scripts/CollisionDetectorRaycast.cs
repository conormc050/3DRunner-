using UnityEngine;

public class CollisionDetectorRaycast : MonoBehaviour
{
    public LayerMask detectionLayers;
    public bool IsColliding { get; private set; }
    public Vector3 rayDirection = Vector3.forward;
    Vector3 finalRayDirection;
    public float rayLength = 1.0f;
    public bool rotateWithTransform = false;

    public delegate void CollisionStateChangedAction(bool state);
    public event CollisionStateChangedAction OnCollisionStateChanged;

    [HideInInspector] public RaycastHit outHit;

    // ✅ Removed Update() – using FixedUpdate version instead

    public void CheckCollision()
    {
        finalRayDirection = rotateWithTransform ? transform.TransformDirection(rayDirection) : rayDirection;

        RaycastHit hit;
        bool hitDetected = Physics.Raycast(transform.position, finalRayDirection.normalized, out hit, rayLength, detectionLayers);
        outHit = hit;

        if (hitDetected != IsColliding)
        {
            SetCollisionState(hitDetected);
        }
    }

    void SetCollisionState(bool state)
    {
        if (IsColliding != state)
        {
            IsColliding = state;
            OnCollisionStateChanged?.Invoke(IsColliding);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 dir = rotateWithTransform ? transform.TransformDirection(rayDirection) : rayDirection;
        Gizmos.DrawRay(transform.position, dir.normalized * rayLength);
    }
}
