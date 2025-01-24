using System.Diagnostics;
using UnityEngine;

public class TimeTravel : MonoBehaviour
{
    public GameObject CurrentVersion;
    public GameObject AlternateVersion;
    bool IsCurrentVersion = true;

    public GameObject shader_snow;
    public GameObject shader_grass;
    public MeshRenderer renderer_snow;
    public MeshRenderer renderer_grass;
    
    public GameObject CameraManager;
    public Switch2D3D switch2D3D;
    public Switch2D3D persp_switch;

    public float duration = 0.75f;
    private float startTime;
    private float max_size;
    public bool canTT = true;

    public AudioSource travelSound;

    void Start()
    {
        
        CurrentVersion.SetActive(true);
        AlternateVersion.SetActive(false);
        renderer_snow = shader_snow.GetComponent<MeshRenderer>();
        renderer_grass = shader_grass.GetComponent<MeshRenderer>();
        switch2D3D = CameraManager.GetComponent<Switch2D3D>();
		
        AudioSource[] sounds = GetComponents<AudioSource>();
        travelSound = sounds[2];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            travelSound.Play();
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
