using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;
    public Vector3 offset = new Vector3(0, 12, -4);
   // Update is called once per frame
    void Update()
    {
        transform.position = target.position + offset;
        transform.LookAt(target); 
    }
}
