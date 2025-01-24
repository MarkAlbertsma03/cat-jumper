using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
public class RotateButtonPress : MonoBehaviour
{
    public Transform Pivot; //this is the object that contains the whole world
    public Transform Player;
    CharacterController cc;
    bool isRotating = false;

    public CinemachineCamera Camera2D;
    public CinemachineCamera Camera3D;
    private GameObject RotateObject;
    private Vector3 press = new Vector3(0f,-0.15f,0f);

    public AudioSource rotateSound;
    
    void Start()
    {
        cc = Player.GetComponent<CharacterController>();
    }
    // void Start()
    // {
    //     RotateObject = GameObject.Find("CatPlayer");
    //     AxisRotation AR = RotateObject.GetComponent<AxisRotation>();
    // }
    private void OnTriggerEnter(Collider collider)
    {
        if(!isRotating)
        {
            Camera2D.CancelDamping(true);
            Camera3D.CancelDamping(true);
            // change pivot of Pivot object to players position, so that when rotating the world rotates around the player
            Transform[] children = new Transform[Pivot.childCount];
            Vector3[] worldpositions = new Vector3[Pivot.childCount];

            for (int i = 0; i < Pivot.childCount; i++)
            {
                children[i] = Pivot.GetChild(i);
                worldpositions[i] = children[i].position;
            }
            Pivot.position = Player.position;
            for (int i =0; i < Pivot.childCount; i++)
            {
                children[i].position = worldpositions[i]; 
            }
            
            StartCoroutine(Rotate());

            //the world moves downwards each time we rotate, so we do this to prevent entering the death y-level
            Pivot.position = new Vector3(Pivot.position.x, 40f, Pivot.position.z);
            cc.enabled = false;
            Player.position = Pivot.position;
            cc.enabled = true;
            Camera2D.CancelDamping(false);
            Camera3D.CancelDamping(false);
        }
    }
    IEnumerator Rotate()
    {
        isRotating = true;
        Quaternion startRotation = Pivot.rotation;
        Quaternion endRotation = startRotation*Quaternion.Euler(0, 0, 90);
        float timer = 0f;
        float duration = 0.5f;
        rotateSound.Play();
        
        while (timer <= duration)
        {
            // Pivot.rotation = Quaternion.Slerp(startRotation, endRotation, timer/duration);
            Pivot.Rotate(0,0,90*Time.deltaTime/duration);
            timer += Time.deltaTime;
            yield return null;
        }

        rotateSound.Stop();
        Pivot.rotation = endRotation;
        isRotating = false;
    }
}
