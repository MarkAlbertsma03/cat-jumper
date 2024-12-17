using UnityEngine;
using System.Collections;

public class Interact : MonoBehaviour
{
    private Transform player;
    private LayerMask interactLayer;
    
    // Awake is called once before Start
    void Awake()
    {
        player = GameObject.Find("CatPlayer").transform;
        interactLayer = LayerMask.NameToLayer("Interact");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Interact Start");
        Debug.Log($"interactLayer is {interactLayer}");
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] colliders = Physics.OverlapSphere(player.position, .1f, interactLayer);
        bool inRange = colliders.Length > 0;
        Debug.Log($"inRange is {inRange}");
        if (Input.GetKeyDown(KeyCode.R) && inRange)
        {
            Debug.Log("Interacted!");
        }
    }
}
