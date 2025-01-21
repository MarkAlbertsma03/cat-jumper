using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class UnlockButton : MonoBehaviour
{
    public GameObject LMDD;
    public LevelManager LM;
    // public Button W1L2;
    // public Button W1L3;
    // public Button W1L4;
    // public Button W2L1;
    // public Button W2L2;
    // public Button W2L3;
    // public Button W2L4;
    // public Button W3L1;
    // public Button W3L2;
    // public Button W3L3;
    // public Button W3L4;

    void Start()
    {
        LMDD = GameObject.Find("LevelManagerDD");
        LevelManager LM = LMDD.GetComponent<LevelManager>();

        for (int i = 2; i <= 12; i++)
        {
            if (LM.LevelUnlocked(i))
            {
                GameObject level = gameObject.transform.GetChild(3 + i).gameObject;
                Button levelbutton = level.GetComponent<Button>();
                levelbutton.interactable = true;
            }
        }
    }
        // if(LM.LevelUnlocked(2))
        // {
        //     W1L2.interactable = true;
        // }
        // if(LM.LevelUnlocked(3))
        // {
        //     W1L3.interactable = true;
        // }
        // if(LM.LevelUnlocked(4))
        // {
        //     W1L4.interactable = true;
        // }
        // if(LM.LevelUnlocked(5))
        // {
        //     W2L1.interactable = true;
        // }
        // if(LM.LevelUnlocked(6))
        // {
        //     W2L2.interactable = true;
        // }
        // if(LM.LevelUnlocked(7))
        // {
        //     W2L3.interactable = true;
        // }
        // if(LM.LevelUnlocked(8))
        // {
        //     W2L4.interactable = true;
        // }
        // if(LM.LevelUnlocked(9))
        // {
        //     W3L1.interactable = true;
        // }
        // if(LM.LevelUnlocked(10))
        // {
        //     W3L2.interactable = true;
        // }
        // if(LM.LevelUnlocked(11))
        // {
        //     W3L3.interactable = true;
        // }
        // if(LM.LevelUnlocked(12))
        // {
        //     W3L4.interactable = true;
        // }
}
