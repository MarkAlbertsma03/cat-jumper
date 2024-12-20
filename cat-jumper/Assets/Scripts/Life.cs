using UnityEngine;

public class Life : MonoBehaviour
{
    public GameObject Heart;
    private GameObject Count;
    private Vector3 scaleChange = new Vector3(-0.1f, -0.1f, -0.1f);
        void Start()
    {
        Count = GameObject.Find("LivesAndCoinsDD");
    }
    void Update()
    {
        Heart.transform.localScale += scaleChange*Time.deltaTime*5;
        if (Heart.transform.localScale.y < 0.75f || Heart.transform.localScale.y > 1.0f)
        {
            scaleChange = -scaleChange;
        }

    }
    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = Count.GetComponent<LivesAndCoinsScript>();
        LAC.PickupLife();
        Heart.SetActive(false);
    }
}
