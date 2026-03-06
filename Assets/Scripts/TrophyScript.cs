using UnityEngine;

public class TrophyScript : MonoBehaviour
{
    public CapturePhoto capturePhoto;
    public RunwayManagerScript runwayManagerScript;
    public void Snap()
    {
       capturePhoto.TakePhoto();
    }

 public void End()
    {
      StartCoroutine(runwayManagerScript.ReturnToTreehouse());
    }


}
