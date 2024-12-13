using UnityEngine;

public class MovingPlatformTim : MonoBehaviour
{
    public GameObject Platform;
    public float min;
    public float max;
    // Update is called once per frame
    void Update()
    {
        Platform.transform.position =new Vector3(Mathf.PingPong(Time.time*2,max-min)+min, transform.position.y, transform.position.z);
    }
}
