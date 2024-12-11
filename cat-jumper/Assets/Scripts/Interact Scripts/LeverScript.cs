using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.UIElements;

public class LeverScript : MonoBehaviour
{
    public Transform player;
    public Transform target;
    public float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs((player.position - transform.position).magnitude) < distance)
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
}
