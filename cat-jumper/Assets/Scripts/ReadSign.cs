using UnityEngine;

public class ReadSign : MonoBehaviour
{
    private Transform sign;
    private Transform player;
    private LayerMask signMask;

    // Awake is called once before Start
    void Awake()
    {
        sign = gameObject.GetComponent<Transform>();
        player = GameObject.Find("CatPlayer").transform;
        signMask = LayerMask.NameToLayer("Sign");
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("ReadSign Start");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("2");
    }
}
