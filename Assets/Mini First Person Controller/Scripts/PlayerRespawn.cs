using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 lastCheckPoint;
    private CharacterController character;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastCheckPoint = transform.position;
        character = GetComponent<CharacterController>();
    }

    public void SetCheckPoint(Vector3 checkPointPosition)
    {
        lastCheckPoint = checkPointPosition;
    }

    public void Respawn()
    {
        transform.position = lastCheckPoint;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
