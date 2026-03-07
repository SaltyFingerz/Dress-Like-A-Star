using UnityEngine;
using System.IO;
using System;

public class CapturePhoto : MonoBehaviour
{//this script is for capturing a photo of the player on the runway and saving it to the desktop.
 //Applied to the PhotoCamera game object in the Runway Scene
    public Camera captureCamera;
    public int width = 1920;
    public int height = 1080;

    public void TakePhoto()
    {
        RenderTexture rt = new RenderTexture(width, height, 24);
        captureCamera.targetTexture = rt;

        Texture2D photo = new Texture2D(width, height, TextureFormat.RGB24, false);

        captureCamera.Render();
        RenderTexture.active = rt;

        photo.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        photo.Apply();

        captureCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        byte[] bytes = photo.EncodeToPNG();

        // Create unique filename using date and time
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string filename = $"UnityPhoto_{timestamp}.png";

        string path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            filename
        );

        File.WriteAllBytes(path, bytes);

        Debug.Log("Saved photo to: " + path);
    }
}
