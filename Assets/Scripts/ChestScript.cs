using UnityEngine;

public class ChestScript : MonoBehaviour
{
    public ParticleSystem stars;
    public GameObject light;

    public GameObject PrincessDressPreview;
    public GameObject TuxedoPreview;
    public GameObject RedDressPreview;

    public GameObject PrincessDressWorn;
    public GameObject TuxedoWorn;
    public GameObject RedDressWorn;

    private void Start()
    {
        if (CompareTag("Clothes"))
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

    public void PrincessDressSelected()
    {
        PrincessDressPreview.SetActive(false);
        PrincessDressWorn.SetActive(true);
        TuxedoWorn.SetActive(false);
        RedDressWorn.SetActive(false);
    }

    public void TuxedoSelected()
    {
        TuxedoPreview.GetComponent<SkinnedMeshRenderer>().enabled = false;
        TuxedoWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        RedDressWorn.SetActive(false);
    }

    public void RedDressSelected()
    {
        RedDressPreview.GetComponent<SkinnedMeshRenderer>().enabled = false;
        RedDressWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        TuxedoWorn.SetActive(false);
    }
}