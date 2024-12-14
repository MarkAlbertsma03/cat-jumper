using UnityEngine;

public class TimeTravel : MonoBehaviour
{
    public GameObject CurrentVersion;
    public GameObject AlternateVersion;
    bool IsCurrentVersion = true;
    void Start()
    {
        CurrentVersion.SetActive(true);
        AlternateVersion.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (IsCurrentVersion)
            {
                CurrentVersion.SetActive(false);
                AlternateVersion.SetActive(true);
            }
            else
            {
                CurrentVersion.SetActive(true);
                AlternateVersion.SetActive(false);
            }
            IsCurrentVersion = !IsCurrentVersion;
        }
    }
}
