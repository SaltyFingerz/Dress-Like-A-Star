using UnityEngine;

public class ChestScript : MonoBehaviour
{
    public ParticleSystem stars;
    public GameObject light;
 

    public void OpenChest()
    {
        stars.Play();
        light.SetActive(true);
    }

    public void CloseChest()
    {
      
        light.SetActive(false);
    }
}
