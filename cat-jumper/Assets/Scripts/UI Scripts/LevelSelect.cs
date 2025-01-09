using System.Collections;
using Microsoft.Unity.VisualStudio.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public GameObject LMDD;
    public LevelManager LM;
    public Animator fadeAnim;

    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        LM = LMDD.GetComponent<LevelManager>();
    }


    public void W1L1()
    {
        if (LM.LevelUnlocked(1))
        {
            StartCoroutine(Level1());
        }
    }

    IEnumerator Level1()
    {
        fadeAnim.SetTrigger("enterLevel");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(1);
    }

    public void W1L2()
    {
        if (LM.LevelUnlocked(2))
        {
            SceneManager.LoadScene(2);
        }
    }
    public void W1L3()
    {
        if (LM.LevelUnlocked(3))
        {
            SceneManager.LoadScene(3);
        }
    }
    public void W1L4()
    {
        if (LM.LevelUnlocked(4))
        {
            SceneManager.LoadScene(4);
        }
    }
    public void W1L5()
    {
        if (LM.LevelUnlocked(5))
        {
            SceneManager.LoadScene(5);
        }
    }
    public void W2L1()
    {
        if (LM.LevelUnlocked(6))
        {
            SceneManager.LoadScene(6);
        }
    }
}
