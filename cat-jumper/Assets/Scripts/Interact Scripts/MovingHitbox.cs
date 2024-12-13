using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class MovingHitbox : MonoBehaviour
{
    private Vector3 scale;
    private Transform player;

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
        player = collider.transform;
        player.parent = transform;
    }

    private void OnTriggerExit(Collider collider)
    {
        collider.transform.parent = null;
    }
}
