using UnityEngine;

public class TrophyScript : MonoBehaviour
{
    //applied to both silver and gold trophy game objects in the runway scene.
    //This script is responsible for triggering the capture photo sequence when the trophy is revealed,
    //as well as triggering the return to the treehouse at the end of the trophy sequence.
    public CapturePhoto capturePhoto;
    public RunwayManagerScript runwayManagerScript;
    public void Snap() //animation event
    {
       capturePhoto.TakePhoto();
    }

 public void End() //animation event
    {
      StartCoroutine(runwayManagerScript.ReturnToTreehouse());
    }


}
