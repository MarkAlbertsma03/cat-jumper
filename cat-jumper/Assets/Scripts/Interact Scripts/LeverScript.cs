using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.UIElements;

public class LeverScript : MonoBehaviour
{
    public Transform player;
    public Transform target;
    public float distance;
    private bool touched = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (touched)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (!target.CompareTag("Activated"))
                {
                    target.tag = "Activated";
                }
                else
                {
                    target.tag = "Untagged";
                }
                Debug.Log("ACTIVATE");
            }
        }
    }
    
    private void OnTriggerEnter(Collider collider)
    {
        touched = true;
    }

    private void OnTriggerExit(Collider collider)
    {
        touched = false;
    }
}
