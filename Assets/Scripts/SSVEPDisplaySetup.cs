using UnityEngine;

public class SSVEPDisplaySetup : MonoBehaviour
{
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