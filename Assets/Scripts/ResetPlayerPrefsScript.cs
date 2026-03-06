using UnityEngine;

public class ResetPlayerPrefsScript : MonoBehaviour
{
    //this script is used to reset playerprefs before building the game.
    //simply set reset to true, press play in editor, and then playerprefs is ready for building. 
    
    public bool reset = false;//should be false before building the game. 

    private void Start()
    {
        if (reset)
        {
         
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
