using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class MovingHitbox : MonoBehaviour
{
    public GameObject movPlat;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter(Collider collider)
    {
        player.transform.parent = movPlat.transform;
    }

    private void OnTriggerExit(Collider collider)
    {
        player.transform.parent = null;
    }
}
