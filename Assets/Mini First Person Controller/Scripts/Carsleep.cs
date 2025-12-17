using Unity.VisualScripting;
using UnityEngine;

public class Carsleep : MonoBehaviour
{
    public AudioSource audioSource;
    public float minDelay = 1f;
    public float maxDelay = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Playsound());
        
    }

    private System.Collections.IEnumerator Playsound()
    {
        while(true)
        {
            float waitTime = Random.Range(minDelay,maxDelay);
            yield return new WaitForSeconds(waitTime);

             if (audioSource!=null)
        {
            audioSource.Play();
        }
        }
    }
}
