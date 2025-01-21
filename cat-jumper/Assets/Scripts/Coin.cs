using System.Runtime.InteropServices;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameObject LACDD;
    public float speed = 180;
    private GameObject parent;

    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
        parent = this.transform.parent.gameObject;
    }

    // void Update()
    // {
    //     transform.Rotate(0,speed*Time.deltaTime,0);
    // }

    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
        LAC.PickupCoins();
        parent.SetActive(false);
    }
}
