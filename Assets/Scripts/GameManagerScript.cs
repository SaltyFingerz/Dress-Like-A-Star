using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManagerScript : MonoBehaviour 
{
    //applied to GameManager object in Treehouse scene.
    //This script controls the game state of the Treehouse scene, as well as the timer for the training phase and the selection of clothes and hats.
    //It also handles the transition to the Runway scene after training is complete.
    public enum GameState 
    { categorySelection, itemSelection, training }
    [SerializeField] private GameState gameState = 0;
    [SerializeField] private GameObject Option1;
    [SerializeField] private GameObject Option2;
    [SerializeField] private GameObject Option3;
    [SerializeField] private Transform clothesChestPP;
    [SerializeField] private Transform hatsChestPP;
    [SerializeField] private Transform item1PP;
    [SerializeField] private Transform item2PP;
    [SerializeField] private Transform item3PP;
    [SerializeField] private GameObject clothesChest;
    [SerializeField] private GameObject hatsChest;
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private Animator eyesAnim;
    [SerializeField] private CountdownScript countdownScript;
    [SerializeField] private GameObject goldTrophy;
    [SerializeField] private GameObject silverTrophy;

    private string Clothes = "base";
    private string Hat = "base";
    bool isClothes = false;
    bool isHats = false;

    private Animator clothesAnimator;
    private Animator hatsAnimator;

    [SerializeField] private BCIEssentials.Behaviours.BCIController bciController;

    private bool wasTrainingRunning;
    private bool wasTrialRunning;
    public float timeRemaining = 120f; // 2 minutes in seconds
    private bool timerIsRunning = false;
    private bool timerHasStarted = false;
    
    // For tracking countdown sounds
    private int lastSecondPlayed = -1;

    private void Awake()
    {
        clothesAnimator = clothesChest.GetComponent<Animator>();
        hatsAnimator = hatsChest.GetComponent<Animator>();
       PlayerPrefs.SetString("SelectedClothes", "base");
         PlayerPrefs.SetString("SelectedHat", "base");

    }

    private void Start()
    {
        // Initialize clock display but don't start timer yet
        UpdateClockDisplay();
        if(PlayerPrefs.GetInt("Gold") == 1) //check if player has won gold trophy (in Runway scene) and if so, display it in the Treehouse
        {
            goldTrophy.SetActive(true);
        }
        if(PlayerPrefs.GetInt("Silver") == 1) //display silver trophy if it has been won in the Runway scene.
        {
            silverTrophy.SetActive(true);
        }

    }

    private void Update()
    {
        bool isTrainingRunning = bciController.IsRunningTraining;
        bool isTrialRunning = bciController.IsRunningTrial;

        // Training just started
        if (isTrainingRunning && !wasTrainingRunning)
        {
            SetGameState((int)GameState.training);
        }

        // Training just ended
        if (!isTrainingRunning && wasTrainingRunning)
        {
            SetGameState((int)GameState.categorySelection); // 0
        }

        // Trial just started AND training is not running (actual gameplay begins)
        if (isTrialRunning && !wasTrialRunning && !isTrainingRunning && !timerHasStarted)
        {
            timerIsRunning = true; //start timer when trial starts, not during training. Player has 'timeRemaining' to complete their outfit.
            timerHasStarted = true;
        }

        wasTrainingRunning = isTrainingRunning;
        wasTrialRunning = isTrialRunning;

        // Update timer
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateClockDisplay();
                PlayCountdownSounds();
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateClockDisplay();
                TimeUp();
            }
        }
    }

    private void PlayCountdownSounds() //play countdown sounds in the last 5 seconds
    {
        if (countdownScript == null)
            return;

        int currentSecond = Mathf.FloorToInt(timeRemaining);
        
        // Play sounds only in the last 5 seconds
        if (currentSecond <= 5 && currentSecond > 0)
        {
            // Only play sound when we cross into a new second
            if (currentSecond != lastSecondPlayed)
            {
                lastSecondPlayed = currentSecond;
                
                // Alternate between tick and tock
                // Odd seconds (5, 3, 1) = tick
                // Even seconds (4, 2) = tock
                if (currentSecond % 2 == 1)
                {
                    countdownScript.PlayTick();
                }
                else
                {
                    countdownScript.PlayTock();
                }
            }
        }
        else if (currentSecond > 5)
        {
            // Reset the tracker when we're above 5 seconds
            lastSecondPlayed = -1;
        }
    }

    private void UpdateClockDisplay()
    {
        if (clockText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            clockText.text = string.Format("{0}:{1:00}", minutes, seconds);
        }
    }

    private void TimeUp()
    {
        PlayerPrefs.SetString("SelectedClothes", Clothes); //save the currently worn outfit so it can be loaded in the next scene.
        PlayerPrefs.SetString("SelectedHat", Hat);
        eyesAnim.SetTrigger("Close");
        bciController.InterruptTrial();
        StartCoroutine(waitToLoad());   
    }

    IEnumerator waitToLoad()
    {
        yield return new WaitForSeconds(2f); // Wait for 2 seconds before loading the next scene for eyelids closing to be seen
        SceneManager.LoadScene("Runway");
    }

    public void SetGameState(int newState)
    {
        gameState = (GameState)newState;
        UpdateGameState();
    }
    
    private void UpdateGameState()
    {
        switch (gameState)
        {
            case GameState.categorySelection:
                Option1.transform.position = clothesChestPP.position; //position option 1 and 2 at the chest positions for category selection
                Option2.transform.position = hatsChestPP.position;
                Option3.GetComponent<SpriteRenderer>().enabled = false; //only two options for category selection, so hide option 3
             
                break;
            case GameState.itemSelection: 
            case GameState.training:
                Option1.transform.position = item1PP.position; //position options 1, 2 and 3 at the item positions for item selection and training
                Option2.transform.position = item2PP.position;
                Option3.GetComponent<SpriteRenderer>().enabled = true; //show option 3 for item selection and training
                Option3.transform.position = item3PP.position;
                break;
        }
    }
    //the following option selection functions are called by each stimulus presenter.
    //They trigger the appropriate animations of the chests depending on the current game state and which chest is open.
    //They also set the currently selected clothes
    public void Option1Selection()
    {
        switch (gameState)
        {
            case GameState.categorySelection:
                if (!isHats) //prevent opening both chests at the same time, if hats chest is already open
                {
                    clothesAnimator.SetTrigger("Open");
                    isClothes = true;
                    isHats = false;
                }
                break;

            case GameState.itemSelection:
                if (isClothes)
                {
                    clothesAnimator.SetTrigger("PrincessDress"); 
                    Clothes = "PrincessDress";
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("TopHat");
                    Hat = "TopHat";
                    isHats = false;
                }
                break;

            case GameState.training:
                break;
        }
    }

    public void Option2Selection()
    {
        switch (gameState)
        {
            case GameState.categorySelection:
                if (!isClothes) //prevent opening both chests at the same time, if clothes chest is already open
                {
                    hatsAnimator.SetTrigger("Open");
                    isHats = true;
                    isClothes = false;
             
                }
                break;
            case GameState.itemSelection:
                if (isClothes)
                {
                    clothesAnimator.SetTrigger("RedDress");
                    Clothes = "RedDress";
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("Crown");
                    Hat = "Crown";
                    isHats = false;
                }
                break;
            case GameState.training:
                break;
        }
    }

    public void Option3Selection()
    {
        switch (gameState)
        {
            case GameState.categorySelection: //should not be possible to select item 3 in category selection, but just in case
                break;
            case GameState.itemSelection:
                if (isClothes)
                {
                    clothesAnimator.SetTrigger("Tuxedo");
                    Clothes = "Tuxedo";
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("WitchHat");
                    Hat = "WitchHat";
                    isHats = false;
                }
                break;
            case GameState.training:
                break;
        }
    }


}
