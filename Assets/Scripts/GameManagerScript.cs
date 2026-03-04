using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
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
    bool isClothes = false;
    bool isHats = false;

    private Animator clothesAnimator;
    private Animator hatsAnimator;

    [SerializeField] private BCIEssentials.Behaviours.BCIController bciController;

    private bool wasTrainingRunning;
    private bool wasTrialRunning;
    private float timeRemaining = 120f; // 2 minutes in seconds
    private bool timerIsRunning = false;
    private bool timerHasStarted = false;

    private void Awake()
    {
        clothesAnimator = clothesChest.GetComponent<Animator>();
        hatsAnimator = hatsChest.GetComponent<Animator>();
    }

    private void Start()
    {
        // Initialize clock display but don't start timer yet
        UpdateClockDisplay();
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
            timerIsRunning = true;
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
        eyesAnim.SetTrigger("Close");
        bciController.InterruptTrial();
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
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("TopHat");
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
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("Crown");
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
                    isClothes = false;
                }
                else if (isHats)
                {
                    hatsAnimator.SetTrigger("WitchHat");
                    isHats = false;
                }
                break;
            case GameState.training:
                break;
        }
    }


    //set game state to item selection, when all clothes have appeared.. after a pause for 3 seconds before starting trial... or state can be before, but there should be a puase.
}
