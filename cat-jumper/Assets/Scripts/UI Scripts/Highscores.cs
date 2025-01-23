using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Highscores : MonoBehaviour
{
    public GameObject W1;
    public GameObject W2;
    public GameObject W3;

    public void OpenW1()
    {
        W1.SetActive(true);
        W2.SetActive(false);
        W3.SetActive(false);
    }
    public void OpenW2()
    {
        W1.SetActive(false);
        W2.SetActive(true);
        W3.SetActive(false);
    }
    public void OpenW3()
    {
        W1.SetActive(false);
        W2.SetActive(false);
        W3.SetActive(true);
    }


    public GameObject ADD;
    public GameObject LSDD;

    void Start()
    {
        ADD = GameObject.Find("AnalyticsDD");
        LSDD = ADD.transform.GetChild(1).gameObject;

        UpdateHighscores();
    }

    public void UpdateHighscores()
    {
        LevelStorage LS = LSDD.GetComponent<LevelStorage>();
        Dictionary<int, levelDataList> lDD = LS.levelDataDictionary;

        for (int k = 0; k < 3; k++)
        {
            Transform world = this.transform.GetChild(k);

            for (int i = 0; i < 4; i++)
            {
                Transform level = world.GetChild(i + 2);

                for (int j = 1; j < 4; j++)
                {
                    Transform textcard = level.GetChild(j);
                    TextMeshProUGUI text = textcard.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
                    if (j == 1)
                    {
                        if (lDD[i].clearTime == int.MaxValue)
                        {
                            text.text = "---";
                        }
                        else
                        {
                            text.text = lDD[i].clearTime.ToString("0");
                        }
                    }
                    else if (j == 2)
                    {
                        if (lDD[i].coins == -1)
                        {
                            text.text = "---";
                        }
                        else
                        {
                            text.text = lDD[i].coins.ToString();
                        }
                    }
                    else
                    {
                        if (lDD[i].deaths == int.MaxValue)
                        {
                            text.text = "---";
                        }
                        else
                        {
                            text.text = lDD[i].deaths.ToString();
                        }
                    }
                }
            }
        }
    } 
}
