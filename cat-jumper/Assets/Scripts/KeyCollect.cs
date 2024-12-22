using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public bool HasKey = false;
    
    public void OnTriggerEnter(Collider collider)
    {
        HasKey = true;
        gameObject.SetActive(false);
    }
}
