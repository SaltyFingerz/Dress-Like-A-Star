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

    public GameObject WitchHatPreview;
    public GameObject WitchHatWorn;

    public GameObject CrownPreview;
    public GameObject CrownWorn;
    public GameObject TopHatPreview;
    public GameObject TopHatWorn;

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
        RedDressPreview.SetActive(true);
        TuxedoPreview.SetActive(true);

        PrincessDressWorn.SetActive(true);
        TuxedoWorn.SetActive(false);
        RedDressWorn.SetActive(false);
    }

    public void TuxedoSelected()
    {
        TuxedoPreview.SetActive(false);
        PrincessDressPreview.SetActive(true);
        RedDressPreview.SetActive(true);

        TuxedoWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        RedDressWorn.SetActive(false);
    }

    public void RedDressSelected()
    {
        RedDressPreview.SetActive(false);
        PrincessDressPreview.SetActive(true);
        TuxedoPreview.SetActive(true);

        RedDressWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        TuxedoWorn.SetActive(false);
    }

    public void WitchHatSelected()
    {
        WitchHatPreview.SetActive(false);
        CrownPreview.SetActive(true);
        TopHatPreview.SetActive(true);

        WitchHatWorn.SetActive(true);
        CrownWorn.SetActive(false);
        TopHatWorn.SetActive(false);
    }

    public void CrownSelected()
    {
        CrownPreview.SetActive(false);
        WitchHatPreview.SetActive(true);
        TopHatPreview.SetActive(true);

        CrownWorn.SetActive(true);
        WitchHatWorn.SetActive(false);
        TopHatWorn.SetActive(false);
    }

    public void TopHatSelected()
    {
        TopHatPreview.SetActive(false);
        WitchHatPreview.SetActive(true);
        CrownPreview.SetActive(true);

        TopHatWorn.SetActive(true);
        WitchHatWorn.SetActive(false);
        CrownWorn.SetActive(false);
    }   
}