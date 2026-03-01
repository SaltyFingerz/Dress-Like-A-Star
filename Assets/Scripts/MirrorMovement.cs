using UnityEngine;

public class MirrorMovement : MonoBehaviour
{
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
