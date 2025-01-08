using UnityEngine;

public class SpinningCoin : MonoBehaviour
{
    private float speed = 180;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,speed*Time.deltaTime,0);
    }
}