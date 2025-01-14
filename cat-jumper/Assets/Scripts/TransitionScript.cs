using UnityEngine;
using System.Collections;

public class TransitionScript : MonoBehaviour
{
    public Material kat_material;
    public float enter_duration;
    public float end_duration;
    public float startTime;

    private bool isEnter = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kat_material.SetFloat("_Progress", 1);
        isEnter = true;
        startTime = Time.time;
    }

    void Update()
    {
        if (kat_material.GetFloat("_Progress") != 0 && isEnter)
        {
            float step = (Time.time - startTime) / enter_duration;
            float alphaLerp = Mathf.SmoothStep(1, 0, step);
            kat_material.SetFloat("_Progress", alphaLerp);
        }
    }

    public IEnumerator LevelEnd()
    {
        isEnter = false;
        startTime = Time.time;
        while (kat_material.GetFloat("_Progress") != 1)
        {
            float step = (Time.time - startTime) / end_duration;
            float alphaLerp = Mathf.SmoothStep(0, 1, step);
            kat_material.SetFloat("_Progress", alphaLerp);
            yield return new WaitForEndOfFrame();
        }
    }
}
