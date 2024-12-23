using UnityEngine;
using TMPro;

public class UI_LivesCounter : MonoBehaviour
{
    //private Vector3 scaleChange = new Vector3(-0.1f, -0.1f, -0.1f);
    //private Vector3 positionChange = new Vector3(0.0f, 0.05f, 0.0f);
    public TextMeshProUGUI LivesCounter;
    private GameObject LACDD;
    public int numLives = 0;
    
    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
    }

    void Update()
    {
        LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
        numLives = LAC.NumLives;
        LivesCounter.text = numLives.ToString("0");
    }
}
