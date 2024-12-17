using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject coin;
    public float speed = 180;
    // Update is called once per frame
    void Update()
    {
        coin.transform.Rotate(0,speed*Time.deltaTime,0);
    }
    public void OnTriggerEnter(Collider collider)
    {
        coin.SetActive(false);
    }
}
