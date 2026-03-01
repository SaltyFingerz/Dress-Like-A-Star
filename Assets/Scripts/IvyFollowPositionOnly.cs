using UnityEngine;

public class IvyFollowPositionOnly : MonoBehaviour
{
    public Transform swingBase;   // drag swing seat here
    public Vector3 offset;        // adjust if needed

    private Quaternion initialRotation;

    void Start()
    {
        // Store original rotation
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Follow position only
        transform.position = swingBase.position + offset;

        // Keep original rotation
        float y = transform.localEulerAngles.y;
        transform.localRotation = Quaternion.Euler(0f, y, 0f);
    }
}
