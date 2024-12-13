using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform startpunt;
    public Transform eindpunt;

    public float duration;
    private float timePassed;
    private float startTime;
    
    private int awakeState = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.CompareTag("Activated"))
        {
            if (awakeState == 0)
            {
                startTime = Time.time;
                awakeState = 1;
            }
            else if (awakeState == 2)
            {
                startTime = Time.time - timePassed;
                awakeState = 1;
            }

            timePassed = Time.time - startTime;
            float step = timePassed / duration;

            float xlerp = Mathf.SmoothStep(startpunt.position.x, eindpunt.position.x, step);
            float ylerp = Mathf.SmoothStep(startpunt.position.y, eindpunt.position.y, step);
            float zlerp = Mathf.SmoothStep(startpunt.position.z, eindpunt.position.z, step);
            transform.position = new Vector3(xlerp, ylerp, zlerp);

            if (step >= 1f)
            {
                (eindpunt, startpunt) = (startpunt, eindpunt);
                startTime = Time.time;
                step = 0f;
            }
        }
        else
        {
            if (awakeState == 1)
            {
                awakeState = 2;
            }
        }
    }
}
