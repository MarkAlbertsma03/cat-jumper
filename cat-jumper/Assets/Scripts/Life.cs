using UnityEngine;

public class Life : MonoBehaviour
{
    public GameObject Heart;
    private Vector3 scaleChange = new Vector3(-0.1f, -0.1f, -0.1f), positionChange = new Vector3(0.0f, 0.05f, 0.0f);
    void Update()
    {
        Heart.transform.localScale += scaleChange*Time.deltaTime*5;
        Heart.transform.position += positionChange*Time.deltaTime;
        if (Heart.transform.localScale.y < 0.75f || Heart.transform.localScale.y > 1.0f)
        {
            scaleChange = -scaleChange;
            positionChange = -positionChange;
        }

    }
    public void OnTriggerEnter(Collider collider)
    {
        Heart.SetActive(false);
    }
}
