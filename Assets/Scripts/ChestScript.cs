using UnityEngine;

public class ChestScript : MonoBehaviour
{
    public ParticleSystem stars;
 

    public void OpenChest()
    {
        stars.Play();
    }
}
