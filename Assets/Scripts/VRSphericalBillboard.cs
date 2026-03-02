using UnityEngine;

public class VRSphericalBillboard : MonoBehaviour
{
    [SerializeField] private Transform centerEye;

    void LateUpdate()
    {
        if (!centerEye) return;

        Vector3 toCamera = centerEye.position - transform.position;
        transform.rotation = Quaternion.LookRotation(-toCamera.normalized);
    }
}