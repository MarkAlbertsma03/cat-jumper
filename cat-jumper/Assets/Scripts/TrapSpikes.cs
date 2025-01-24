using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TrapSpikes : MonoBehaviour
{
    private Vector3 popup = new Vector3(0f,0.15f,0f);
    private GameObject Player;
    void Start()
    {
        Player = GameObject.Find("CatPlayer");
    }
    private void OnTriggerEnter(Collider collider)
    {
        collider.gameObject.SetActive(false);
        transform.position += popup;
        PlayerMovement PM = Player.GetComponent<PlayerMovement>();
        PM.IsDead = true;
        StartCoroutine(PM.KillRoutine(PM.waitTime));
    }
}

