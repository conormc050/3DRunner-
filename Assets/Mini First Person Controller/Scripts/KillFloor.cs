using UnityEngine;

public class KillFloor : MonoBehaviour
{

    public Transform resetPoint;

    public void OnTriggerEnter3D(Collider other)
    {
        //Debug.Log("collision entered huh" + collision.gameObject.name);
        if (other.CompareTag("Player"))
        {
            other.transform.position = resetPoint.position;
        }
    }
}
