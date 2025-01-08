using System.Runtime.InteropServices;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameObject LACDD;
    public float speed = 180;

    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
    }

    // void Update()
    // {
    //     transform.Rotate(0,speed*Time.deltaTime,0);
    // }

    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
        LAC.PickupCoins();
        gameObject.SetActive(false);
    }
}
