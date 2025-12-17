using UnityEngine;
using UnityEngine.UIElements;

public class TeleportTriger : MonoBehaviour
{
    [SerializeField] private Transform dest;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            other.transform.position = dest.position;
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
