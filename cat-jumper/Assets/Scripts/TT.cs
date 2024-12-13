using UnityEngine;

public class TT : MonoBehaviour
{
    public GameObject Snow;
    public GameObject Grass;
    private Switch2D3D switch2D3D;

    void Start()
    {
        Switch2D3D switch2D3D = GetComponent<Switch2D3D>();
    }
    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.O))
        {
            Snow.SetActive(true);
            Grass.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            Snow.SetActive(false);
            Grass.SetActive(true);
        }
    }
}
