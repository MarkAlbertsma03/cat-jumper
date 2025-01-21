using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    public void SelectLevel(int level)
    {
        if (LM.LevelUnlocked(level))
        {
            StartCoroutine(EnterLevel(level));
        }
    }

    IEnumerator EnterLevel(int level)
    {
        fadeAnim.SetTrigger("enterLevel");
        LM.levelEverEntered = true;
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(level);
    }
}
//     public void W1L1()
//     {
//         if (LM.LevelUnlocked(1))
//         {
//             StartCoroutine(Level1());
//         }
//     }

//     IEnumerator Level1()
//     {
//         fadeAnim.SetTrigger("enterLevel");
//         yield return new WaitForSeconds(1f);
//         SceneManager.LoadScene(1);
//     }

//     public void W1L2(int value)
//     {
//         if (LM.LevelUnlocked(2))
//         {
//             Debug.Log(value);
//             //SceneManager.LoadScene(2);
//         }
//     }
//     public void W1L3()
//     {
//         if (LM.LevelUnlocked(3))
//         {
//             SceneManager.LoadScene(3);
//         }
//     }
//     public void W1L4()
//     {
//         if (LM.LevelUnlocked(4))
//         {
//             SceneManager.LoadScene(4);
//         }
//     }
//     public void W2L1()
//     {
//         if (LM.LevelUnlocked(5))
//         {
//             SceneManager.LoadScene(5);
//         }
//     }
//     public void W2L2()
//     {
//         if (LM.LevelUnlocked(6))
//         {
//             SceneManager.LoadScene(6);
//         }
//     }
//     public void W2L3()
//     {
//         if (LM.LevelUnlocked(7))
//         {
//             SceneManager.LoadScene(7);
//         }
//     }
//     public void W2L4()
//     {
//         if (LM.LevelUnlocked(8))
//         {
//             SceneManager.LoadScene(8);
//         }
//     }
//     public void W3L1()
//     {
//         if (LM.LevelUnlocked(9))
//         {
//             SceneManager.LoadScene(9);
//         }
//     }
//     public void W3L2()
//     {
//         if (LM.LevelUnlocked(10))
//         {
//             SceneManager.LoadScene(10);
//         }
//     }
//     public void W3L3()
//     {
//         if (LM.LevelUnlocked(11))
//         {
//             SceneManager.LoadScene(11);
//         }
//     }
//     public void W3L4()
//     {
//         if (LM.LevelUnlocked(12))
//         {
//             SceneManager.LoadScene(12);
//         }
//     }
// }
