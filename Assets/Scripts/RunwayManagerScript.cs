using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
public class RunwayManagerScript : MonoBehaviour
{//applied to the RunwayManager game object in the runway scene.
    [SerializeField] private TextMeshProUGUI score1;
    [SerializeField] private TextMeshProUGUI score2;
    [SerializeField] private TextMeshProUGUI score3;

    [SerializeField] private Animator goldTrophyAnim;
    [SerializeField] private Animator silverTrophyAnim;
    [SerializeField] private ParticleSystem goldPS;
    [SerializeField] private ParticleSystem silverPS;
    [SerializeField] private GameObject goldLight;
    [SerializeField] private GameObject silverLight;
    [SerializeField] private Animator eyeLids;

    public GameObject PrincessDress;
    public GameObject RedDress;
    public GameObject Tuxedo;
    public GameObject TopHat;
    public GameObject Crown;
    public GameObject WitchHat;

    private AudioSource audioSource;
    public AudioClip drumRoll;
    public AudioClip applause;
    public AudioClip chimes;
    private int trophy = 0; //0 is no tropy, 1 is for silver, 2 for gold. 
                            // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        //open the eyelids at the start of the scene.
        //This gives time for the sparkly shader to adjust, as well as being a transition across scenes.
        eyeLids.SetBool("Runway", true);

        //Load the outfit the player chose in the Treehouse scene.
        if (PlayerPrefs.GetString("SelectedClothes") == "PrincessDress")
        {
            PrincessDress.SetActive(true);
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "Tuxedo")
        {
            Tuxedo.SetActive(true);
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "RedDress")
        {
            RedDress.SetActive(true);
        }
        
         if(PlayerPrefs.GetString("SelectedHat") == "Crown")
        {
            Crown.SetActive(true);
        }
        else if(PlayerPrefs.GetString("SelectedHat") == "TopHat")
        {
            TopHat.SetActive(true);
        }
         else if (PlayerPrefs.GetString("SelectedHat") == "WitchHat")
        {
            WitchHat.SetActive(true);
        }


    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        //decide the score based on the clothes combo. Judge number 2 always gives 10.

        score2.text = "10";
        
        if(PlayerPrefs.GetString("SelectedClothes") == "Tuxedo" && PlayerPrefs.GetString("SelectedHat") == "TopHat")
        {
            score1.text = "10";
            score3.text = "10";
            trophy = 2; // Gold trophy
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "Tuxedo" && PlayerPrefs.GetString("SelectedHat") != "TopHat")
        {
            score1.text = "9";
            score3.text = "8";
            trophy = 1; // Silver trophy
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "PrincessDress" && PlayerPrefs.GetString("SelectedHat") == "Crown")
        {
            score1.text = "10";
            score3.text = "10";
            trophy = 2; // Gold trophy
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "PrincessDress" && PlayerPrefs.GetString("SelectedHat") != "Crown")
        {
            score1.text = "9";
            score3.text = "9";
            trophy = 1; // Silver trophy
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "RedDress" && PlayerPrefs.GetString("SelectedHat") == "base")
        {
            score1.text = "10";
            score3.text = "10";
            trophy = 2; // Gold trophy
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "RedDress" && PlayerPrefs.GetString("SelectedHat") != "base")
        {
            score1.text = "9";
            score3.text = "9";
            trophy = 1; // Silver trophy
        }
       

    }

    public void PlayDrumRoll() //called by JudgingSequenceHandler during score and trophy reveals.
    {
        audioSource.PlayOneShot(drumRoll);
    }
    public void PlayApplause() //called by JudgingSequenceHandler during score and trophy reveals.
    {
         audioSource.PlayOneShot(applause);
    }

    public IEnumerator TrophySequence() //called by JudgingSequenceHandler. Awards the trophy based on the player's outfit rating.
    {
       PlayDrumRoll();
        yield return new WaitForSeconds(2);
        if(trophy == 2)
        {
            goldTrophyAnim.SetTrigger("Win");
            goldPS.Play();
            goldLight.SetActive(true);
            PlayerPrefs.SetInt("Gold", 1);// Save the trophy type for the next scene
            audioSource.PlayOneShot(chimes);
            yield return new WaitForSeconds(0.76f);
            PlayApplause();
            yield return new WaitForSeconds(2f);
         

        }
        else
        {
            silverTrophyAnim.SetTrigger("Win");
            silverPS.Play();
            silverLight.SetActive(true);
            PlayerPrefs.SetInt("Silver", 1); // Save the trophy type for the next scene
            audioSource.PlayOneShot(chimes);
            yield return new WaitForSeconds(0.76f);
            PlayApplause();
            yield return new WaitForSeconds(2f);
           
        }


    }

    public IEnumerator ReturnToTreehouse() //animation event from trophy animation.
    {
        eyeLids.SetTrigger("Close");
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("Treehouse");
    }

}
