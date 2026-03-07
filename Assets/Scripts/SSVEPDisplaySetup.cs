using UnityEngine;

public class SSVEPDisplaySetup : MonoBehaviour
{//script used to try to set up the display settings for the SSVEP experiment.
 //Not used because it only works on Android builds not PCVR. 
 //For PCVR, Target Frequency can be selected via settings in Meta Horizon app (for quest 3). 
    [Header("Desired Refresh Rate")]
    public float desiredRefreshRate = 72f;

    void Start()
    {
        Debug.Log("----- SSVEP Display Setup -----");

        // Disable VSync
        QualitySettings.vSyncCount = 0;

        // Set Unity target framerate
        Application.targetFrameRate = (int)desiredRefreshRate;

        Debug.Log("Unity Target FPS: " + Application.targetFrameRate);


    }

    void Update()
    {
        if (Time.frameCount % 300 == 0)
        {
            float fps = 1f / Time.smoothDeltaTime;
            Debug.Log("FPS: " + fps);
        }
    }
}