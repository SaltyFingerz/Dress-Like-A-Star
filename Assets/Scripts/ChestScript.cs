using UnityEngine;

public class ChestScript : MonoBehaviour
{
    public ParticleSystem stars;
    public GameObject light;
    private void Start()
    {
        if(CompareTag("Clothes"))
        { GetComponent<Animator>().SetBool("Clothes", true); }
    
    }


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
