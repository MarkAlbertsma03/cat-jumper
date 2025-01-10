using Unity.VisualScripting;
using UnityEngine;

public class Life : MonoBehaviour
{
    private GameObject LACDD;
    private Vector3 scaleChange = new Vector3(-0.1f, -0.1f, -0.1f);
    
    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
    }
    
    // void Update()
    // {
    //     transform.localScale += 5 * Time.deltaTime * scaleChange;
    //     if (transform.localScale.y < 0.75f || transform.localScale.y > 1.0f)
    //     {
    //         scaleChange = -scaleChange;
    //     }
    // }
    
    public void OnTriggerEnter(Collider collider)
    {
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
        LAC.PickupLife();
        gameObject.SetActive(false);
    }
}
