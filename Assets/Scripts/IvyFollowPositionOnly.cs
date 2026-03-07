using UnityEngine;

public class IvyFollowPositionOnly : MonoBehaviour
{
    //applied to the parent object of each branch of ivy or ballons, that are attached to the seat/swing of the player
    // this script makes the branches follow the position of the swing seat, but not the rotation
    public Transform swingBase;  
  

    void LateUpdate()
    {
        // Follow position only
        transform.position = swingBase.position;

  
       
    }
}
