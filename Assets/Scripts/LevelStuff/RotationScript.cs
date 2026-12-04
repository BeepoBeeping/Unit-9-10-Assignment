using Unity.VisualScripting;
using UnityEngine;


public class RotationScript : MonoBehaviour
{
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float accelx = Input.acceleration.x;

        float angle = Mathf.Asin(accelx) * Mathf.Rad2Deg;

        transform.eulerAngles = new Vector3(0, 0, -angle);

        if (gameObject.transform.rotation.eulerAngles.y >= 0 || gameObject.transform.rotation.eulerAngles.y <= 0)
        {
            gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, 0, gameObject.transform.eulerAngles.z);
        }

        if (gameObject.transform.rotation.eulerAngles.x >= 0 || gameObject.transform.rotation.eulerAngles.x <= 0)
        {
            gameObject.transform.eulerAngles = new Vector3(0, gameObject.transform.eulerAngles.y, gameObject.transform.eulerAngles.z);
        }
    }
}
