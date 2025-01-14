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

    public float duration = 0.75f;
    private float startTime;
    private float max_size;
    public bool canTT = true;

    void Start()
    {
        CurrentVersion.SetActive(true);
        AlternateVersion.SetActive(false);
        renderer_snow = shader_snow.GetComponent<MeshRenderer>();
        renderer_grass = shader_grass.GetComponent<MeshRenderer>();
        switch2D3D = CameraManager.GetComponent<Switch2D3D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && canTT)
        {
            if (!IsCurrentVersion)
            {
                shader_snow.SetActive(true);
            }
            else
            {
                shader_grass.SetActive(true);
            }

            if (switch2D3D.isView2D)
            {
                max_size = 29f;
            }
            else
            {
                max_size = 11f;
            }

            startTime = Time.time;
            IsCurrentVersion = !IsCurrentVersion;
            canTT = false;
        }

        if (shader_snow.activeSelf)
        {
            ShaderSnow();
        }
        if (shader_grass.activeSelf)
        {
            ShaderGrass();
        }
    }

    void ShaderSnow()
    {
        float step = (Time.time - startTime) / duration;
        float scaleLerp = Mathf.SmoothStep(0, max_size, step);
        float alphaLerp = Mathf.SmoothStep(1, 0, step);
        shader_snow.transform.localScale = new Vector3(scaleLerp, scaleLerp, scaleLerp);
        renderer_snow.material.SetFloat("_alpha", alphaLerp);
        if (step >= 0.5f)
        {
            CurrentVersion.SetActive(false);
            AlternateVersion.SetActive(true);
        }
        if (step >= 1f)
        {
            shader_snow.SetActive(false);
            shader_snow.transform.localScale = new Vector3(0, 0, 0);
            renderer_snow.material.SetFloat("_alpha", 1);
            canTT = true;
        }
    }

    void ShaderGrass()
    {
        float step = (Time.time - startTime) / duration;
        float scaleLerp = Mathf.SmoothStep(max_size, 0, step);
        float alphaLerp = Mathf.SmoothStep(1, 0, step);
        shader_grass.transform.localScale = new Vector3(scaleLerp, scaleLerp, scaleLerp);
        renderer_grass.material.SetFloat("_alpha", alphaLerp);
        if (step >= 0.65f)
        {
            AlternateVersion.SetActive(false);
            CurrentVersion.SetActive(true);
        }
        if (step >= 1f)
        {
            shader_grass.SetActive(false);
            shader_grass.transform.localScale = new Vector3(max_size, max_size, max_size);
            renderer_grass.material.SetFloat("_alpha", 1);
            canTT = true;
        }
    }
}
