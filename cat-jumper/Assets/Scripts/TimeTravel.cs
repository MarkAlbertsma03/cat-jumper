using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;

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

    public float duration = 0.65f;
    private float startTime;
    private float max_size;
    public float max_size_2d = 22f;
    public float max_size_3d = 10f;
    
    public bool canTT = true;
    private int inc = 0;

    public AudioSource travelSound;

    void Start()
    {
        if (CurrentVersion && AlternateVersion)
        {
            CurrentVersion.SetActive(true);
            AlternateVersion.SetActive(false);
        }
        else
        {
            canTT = false;
        }
        renderer_snow = shader_snow.GetComponent<MeshRenderer>();
        renderer_grass = shader_grass.GetComponent<MeshRenderer>();
        switch2D3D = CameraManager.GetComponent<Switch2D3D>();
		
        AudioSource[] sounds = GetComponents<AudioSource>();
        travelSound = sounds[2];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && canTT)
        {
            shader_snow.SetActive(true);
            travelSound.Play();

            if (switch2D3D.isView2D)
            {
                max_size = max_size_2d;
            }
            else
            {
                max_size = max_size_3d;
            }

            startTime = Time.time;
            canTT = false;
        }
        ChangeVersion();
    }

    void ChangeVersion()
    {
        if (shader_snow.activeSelf)
        {
            float step = inc + (Time.time - startTime) / duration;
            float scaleLerp;

            if (inc == 0)
            {
                scaleLerp = Mathf.SmoothStep(0, max_size, step);
            }
            else
            {
                scaleLerp = Mathf.SmoothStep(max_size, 0, step - 1);
            }
            
            shader_snow.transform.localScale = new Vector3(scaleLerp, scaleLerp, scaleLerp);

            if (step >= 1f && inc == 0)
            {
                startTime = Time.time;
                step = 0;
                inc = 1;

                if (IsCurrentVersion)
                {
                    CurrentVersion.SetActive(false);
                    AlternateVersion.SetActive(true);
                    IsCurrentVersion = false;
                }
                else
                {
                    CurrentVersion.SetActive(true);
                    AlternateVersion.SetActive(false);
                    IsCurrentVersion = true;
                }
            }

            if (step >= 2f && inc == 1)
            {
                inc = 0;
                canTT = true;
                shader_snow.SetActive(false);
            }
        }
    }



    void ShaderSnow()
    {
        float step = (Time.time - startTime) / duration;
        float scaleLerp = Mathf.SmoothStep(0, max_size, step);
        shader_snow.transform.localScale = new Vector3(scaleLerp, scaleLerp, scaleLerp);
        if (step >= 0.5f)
        {
            CurrentVersion.SetActive(false);
            AlternateVersion.SetActive(true);
        }
        if (step >= 1f)
        {
            shader_snow.SetActive(false);
            shader_snow.transform.localScale = new Vector3(0, 0, 0);
            startTime = Time.time;
        }

    }

    void ShaderGrass()
    {
        float step = (Time.time - startTime) / duration;
        float scaleLerp = Mathf.SmoothStep(max_size, 0, step);
        shader_grass.transform.localScale = new Vector3(scaleLerp, scaleLerp, scaleLerp);
        if (step >= 0.65f)
        {
            AlternateVersion.SetActive(false);
            CurrentVersion.SetActive(true);
        }
        if (step >= 1f)
        {
            shader_grass.SetActive(false);
            shader_grass.transform.localScale = new Vector3(max_size, max_size, max_size);
            canTT = true;
        }
    }
}
