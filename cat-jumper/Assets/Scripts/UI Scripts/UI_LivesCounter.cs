using UnityEngine;

public class UI_LivesCounter : MonoBehaviour
{
    public GameObject Life;
    public GameObject Count;
    public float speed = 180;
    void Start()
    {
        Count = GameObject.Find("LivesAndCoinsDD");
    }
    // Update is called once per frame
    void Update()
    {
        Life.transform.Rotate(0,speed*Time.deltaTime,0);
    }
    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = Count.GetComponent<LivesAndCoinsScript>();
        LAC.PickupCoins();
        Life.SetActive(false);
    }
}
