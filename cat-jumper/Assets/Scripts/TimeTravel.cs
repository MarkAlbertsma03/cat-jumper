using UnityEngine;

public class TimeTravel : MonoBehaviour
{
    public GameObject CurrentVersion;
    public GameObject AlternateVersion;
    void Start()
    {
        CurrentVersion.SetActive(true);
        AlternateVersion.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            CurrentVersion.SetActive(true);
            AlternateVersion.SetActive(false);
            
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            CurrentVersion.SetActive(false);
            AlternateVersion.SetActive(true);
            
        }
    }
}
