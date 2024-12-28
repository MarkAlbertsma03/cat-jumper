using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public GameObject door;
    
    public void OnTriggerEnter(Collider collider)
    {
        door.tag = "Activated";
        door.transform.GetChild(0).gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}
