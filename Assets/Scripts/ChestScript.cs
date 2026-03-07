using System.Collections;
using UnityEngine;

public class ChestScript : MonoBehaviour
{//this script is applied to both chests in the Treehouse scene.
 //It is used to control the opening and closing of the chests, as well as the selection of items within the chests.
    public ParticleSystem stars;
    public GameManagerScript gameManager;
    public GameObject light;

    //only need to assign the below game objects that are in the respective chest.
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

    private AudioSource audioSource;
    public AudioClip whoosh1;
    public AudioClip whoosh2;
    public AudioClip chimes;
    public AudioClip chestOpenSFX;
    public AudioClip chestCloseSFX;
    public AudioClip popSFX;

    private void Start()
    {
        if (CompareTag("Clothes"))
        { GetComponent<Animator>().SetBool("Clothes", true); }

        audioSource = GetComponent<AudioSource>();

    }


    public void OpenChest() //ainmation event at start of chest opening animation
    {
        stars.Play();
        light.SetActive(true);
       StartCoroutine(OpenChestSFX());

    }

    IEnumerator OpenChestSFX()
    {
        audioSource.PlayOneShot(chestOpenSFX);
        yield return new WaitForSeconds(0.2f);
        audioSource.PlayOneShot(chimes);
        yield return new WaitForSeconds(0.1f);
        audioSource.PlayOneShot(whoosh2);
        yield return new WaitForSeconds(0.1f);
        audioSource.PlayOneShot(whoosh2);
    }

    public void ChestOpened() //animation event at end of chest opening animation
    {
        gameManager.SetGameState(1); //set stimulus presenters to item selection 
    }

    public IEnumerator CloseChestSFX() //animation event at start of chest closing animation
    {
        audioSource.PlayOneShot(whoosh2);
        yield return new WaitForSeconds(0.4f);
        audioSource.PlayOneShot(chestCloseSFX);
       
    }

    public void CloseChest() //animation event at end of chest closing animation
    {
        GetComponent<Animator>().ResetTrigger("Open");
        light.SetActive(false);
        gameManager.SetGameState(0); //set stimulus presenters to category selection 
    }

    public void PrincessDressSelected() //animation event
    {
        PrincessDressPreview.SetActive(false);
        RedDressPreview.SetActive(true);
        TuxedoPreview.SetActive(true);

        PrincessDressWorn.SetActive(true);
        TuxedoWorn.SetActive(false);
        RedDressWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }

    public void TuxedoSelected() //animation event
    {
        TuxedoPreview.SetActive(false);
        PrincessDressPreview.SetActive(true);
        RedDressPreview.SetActive(true);

        TuxedoWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        RedDressWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }

    public void RedDressSelected() //animation event
    {
        RedDressPreview.SetActive(false);
        PrincessDressPreview.SetActive(true);
        TuxedoPreview.SetActive(true);

        RedDressWorn.SetActive(true);
        PrincessDressWorn.SetActive(false);
        TuxedoWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }

    public void WitchHatSelected() //animation event
    {
        WitchHatPreview.SetActive(false);
        CrownPreview.SetActive(true);
        TopHatPreview.SetActive(true);

        WitchHatWorn.SetActive(true);
        CrownWorn.SetActive(false);
        TopHatWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }

    public void CrownSelected() //animation event
    {
        CrownPreview.SetActive(false);
        WitchHatPreview.SetActive(true);
        TopHatPreview.SetActive(true);

        CrownWorn.SetActive(true);
        WitchHatWorn.SetActive(false);
        TopHatWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }

    public void TopHatSelected() //animation event
    {
        TopHatPreview.SetActive(false);
        WitchHatPreview.SetActive(true);
        CrownPreview.SetActive(true);

        TopHatWorn.SetActive(true);
        WitchHatWorn.SetActive(false);
        CrownWorn.SetActive(false);

        audioSource.PlayOneShot(popSFX);
    }   

    public IEnumerator SelectionSFX() //called at start of selection animations (animation event)
    {     
        audioSource.PlayOneShot(whoosh1);
        yield return null;
    }
}