using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public GameObject door;
    
    public void OnTriggerEnter(Collider collider)
    {
        door.tag = "Activated";
        gameObject.SetActive(false);
    }
}
