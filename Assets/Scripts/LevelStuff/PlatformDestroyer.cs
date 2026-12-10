using System.Diagnostics.Metrics;
using UnityEngine;

public class PlatformDestroyer : MonoBehaviour
{

   

    float countdown = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, countdown);
    }

    // Update is called once per frame
    void Update()
    {
 
    }
}
