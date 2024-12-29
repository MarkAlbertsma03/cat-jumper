using UnityEngine;
using Unity.Mathematics;
using Unity.Cinemachine;
using System.Collections;

public class Interact : MonoBehaviour
{
    private GameObject interactObject;
    private Transform player;
    private CinemachineCamera camera2D;
    
    // Awake is called once before Start
    void Awake()
    {
        interactObject = gameObject;
        player = GameObject.Find("CatPlayer").transform;
        camera2D = GameObject.Find("2D Camera").GetComponent<CinemachineCamera>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (interactObject.name == "Sign")
        {
            GameObject textbox = interactObject.transform.GetChild("Textbox");
            textbox.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float dx = Mathf.Pow(interactObject.transform.position.x - player.position.x, 2);
        float dy = Mathf.Pow(interactObject.transform.position.y - player.position.y, 2);
        float dz = Mathf.Pow(interactObject.transform.position.z - player.position.z, 2);

        float distance = Mathf.Sqrt(dx + dy + dz);

        if (camera2D.Priority == 1)
        {
            distance = Mathf.Sqrt(dx + dy);
        }
        
        if (distance < 1f && Input.GetKeyDown(KeyCode.R))
        {
            if (interactObject.name == "Sign")
            {
                SignInteraction();
            }
        }    
    }

    public void SignInteraction()
    {
        textbox.SetActive(true);
    }
}
