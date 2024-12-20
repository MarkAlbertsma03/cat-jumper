using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject coin;
    private GameObject Count;
    public float speed = 180;
    void Start()
    {
        Count = GameObject.Find("LivesAndCoinsDD");
    }
    // Update is called once per frame
    void Update()
    {
        coin.transform.Rotate(0,speed*Time.deltaTime,0);
    }
    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = Count.GetComponent<LivesAndCoinsScript>();
        LAC.PickupCoins();
        coin.SetActive(false);
    }
}
