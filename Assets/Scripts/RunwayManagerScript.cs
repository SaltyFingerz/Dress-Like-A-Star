using UnityEngine;
using TMPro;
public class RunwayManagerScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI score1;
    [SerializeField] private TextMeshProUGUI score2;
    [SerializeField] private TextMeshProUGUI score3;

    private AudioSource audioSource;
    public AudioClip drumRoll;
    public AudioClip applause;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        //decide the score based on the clothes combo. Judge number 2 always gives 10.

        score2.text = "10";
        
        if(PlayerPrefs.GetString("SelectedClothes") == "Tuxedo" && PlayerPrefs.GetString("SelectedHat") == "TopHat")
        {
            score1.text = "10";
            score3.text = "10";
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "Tuxedo" && PlayerPrefs.GetString("SelectedHat") != "TopHat")
        {
            score1.text = "9";
            score3.text = "8";
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "PrincessDress" && PlayerPrefs.GetString("SelectedHat") == "Crown")
        {
            score1.text = "10";
            score3.text = "10";
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "PrincessDress" && PlayerPrefs.GetString("SelectedHat") != "Crown")
        {
            score1.text = "9";
            score3.text = "9";
        }
        else if(PlayerPrefs.GetString("SelectedClothes") == "RedDress" && PlayerPrefs.GetString("SelectedHat") == "base")
        {
            score1.text = "10";
            score3.text = "10";
        }
        else 
        {
            score1.text = "9";
            score3.text = "9";
        }
       

    }

    public void PlayDrumRoll() 
    {
        audioSource.PlayOneShot(drumRoll);
    }
    public void PlayApplause()
    {
               audioSource.PlayOneShot(applause);
    }


}
