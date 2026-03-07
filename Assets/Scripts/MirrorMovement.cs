using UnityEngine;

public class MirrorMovement : MonoBehaviour
{
    //this script was an experiment to make the mirror in the runway scene move in a way that mimics the player's movement, but in a way that is consistent with the mirror's perspective.
    //It was ultimately not used in the final version of the game, but it was a fun experiment to try out.
    public Transform player;
    public Transform mirror;
   
    // Update is called once per frame
    void Update()
    {
        Vector3 localPlayer = mirror.InverseTransformPoint(player.position);
        transform.position = mirror.TransformPoint(new Vector3(localPlayer.x, localPlayer.y, mirror.transform.position.z - player.transform.position.z));
        Vector3 lookatmirror = mirror.TransformPoint(new Vector3(-localPlayer.x, localPlayer.y, localPlayer.z));
        transform.LookAt(lookatmirror);
    }
}
