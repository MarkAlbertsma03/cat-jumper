using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public GameObject Key;
    public bool HasKey = false;
    public void OnTriggerEnter(Collider collider)
    {
        HasKey = true;
        Key.SetActive(false);
    }
}
