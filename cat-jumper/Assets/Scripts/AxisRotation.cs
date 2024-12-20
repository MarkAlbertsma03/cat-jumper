using UnityEngine;

public class AxisRotation : MonoBehaviour
{   
    public Transform Pivot; //this is the object that contains the whole world
    public Transform Player;
    CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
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
            
            Pivot.Rotate(0, 0, 90);

            //the world moves downwards each time we rotate, so we do this to prevent entering the death y-level
            Pivot.position = new Vector3(Pivot.position.x, 10f, Pivot.position.z);
            cc.enabled = false;
            Player.position = Pivot.position;
            cc.enabled = true;
        }
    }
}
