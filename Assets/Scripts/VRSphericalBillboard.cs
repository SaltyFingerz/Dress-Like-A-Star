using UnityEngine;

public class VRSphericalBillboard : MonoBehaviour
{
    //scripts attached to stimulus presenter game objects in the Treehouse scene, makes them always face the player.
    [SerializeField] private Transform centerEye;

    void LateUpdate()
    {
        if (!centerEye) return;

        Vector3 toCamera = centerEye.position - transform.position;
        transform.rotation = Quaternion.LookRotation(-toCamera.normalized);
    }
}