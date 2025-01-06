using UnityEngine;
using Unity.Mathematics;
using Unity.Cinemachine;
using System.Collections;

public class SignInteract : MonoBehaviour
{
    private GameObject Sign;
    private GameObject textbox;
    private Transform player;
    private CinemachineCamera camera2D;
    
    // Awake is called once before Start
    void Awake()
    {
        Sign = gameObject;
        textbox = Sign.transform.Find("Textbox").gameObject;
        player = GameObject.Find("CatPlayer").transform;
        camera2D = GameObject.Find("2D Camera").GetComponent<CinemachineCamera>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textbox.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(Sign.transform.position, player.position);

        if (camera2D.Priority == 1)
        {
            float dx = Mathf.Abs(Sign.transform.position.x - player.position.x);
            float dy = Mathf.Abs(Sign.transform.position.y - player.position.y);
            distance = Mathf.Sqrt(dx * dx + dy * dy);
        }
        
        if (distance < 1f && Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Interacted");
            StartCoroutine(Reading());
        }
    }

    IEnumerator Reading()
    {
        textbox.SetActive(true);
        
        while (!Input.GetKeyDown(KeyCode.R))
        {
            yield return null;
        }
        
        textbox.SetActive(false);
    }
}
