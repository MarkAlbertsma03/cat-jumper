using UnityEngine;
using System.Collections;

public class KeyCollect : MonoBehaviour
{
    public GameObject door;
    public AudioSource keySound;
    public Animator animator;
    public PlayerMovement mov;
    
    public void OnTriggerEnter(Collider collider)
    {
        door.tag = "Activated";
        door.transform.GetChild(0).gameObject.SetActive(false);
        door.transform.GetChild(1).gameObject.SetActive(true);
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        gameObject.GetComponent<BoxCollider>().enabled = false;
        StartCoroutine(DestroyAfterSound());
    }
    
    private IEnumerator DestroyAfterSound()
    {
        keySound.Play();
        
        animator.SetTrigger("CollectKey");
        mov.controller.enabled = false;
        yield return new WaitForSeconds(2f);
        mov.controller.enabled = true;
        gameObject.SetActive(false);
    }
}
