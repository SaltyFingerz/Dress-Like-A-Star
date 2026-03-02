using UnityEngine;

public class IvyFollowPositionOnly : MonoBehaviour
{
    public Transform swingBase;   // drag swing seat here
        // adjust if needed



    void LateUpdate()
    {
        // Follow position only
        transform.position = swingBase.position;

  
       
    }
}
