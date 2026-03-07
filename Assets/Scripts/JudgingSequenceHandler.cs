using System.Collections;
using UnityEngine;

public class JudgingSequenceHandler : MonoBehaviour
{
    //applied to the CameraOrigin and each judge game object in the runway scene.
    //This script is responsible for triggering the animations and sound effects of the judges during the judging sequence.
    //Lastly, it triggers the trophy sequence at the end of the runway show

    public Animator nextJudgeAnim;
    public GameObject runwayManager;
    private RunwayManagerScript runwayManagerScript;

    private void Start()
    {
        runwayManagerScript = runwayManager.GetComponent<RunwayManagerScript>();
    }

    public IEnumerator triggerScore() //trigger the sequence of the next judge's score reveal. Animation event
    { 
        runwayManagerScript.PlayDrumRoll();
        yield return new WaitForSeconds(2f);
        nextJudgeAnim.SetTrigger("Score");
        yield return new WaitForSeconds(1f);
        runwayManagerScript.PlayApplause();
    }

    public IEnumerator triggerTrophy() //trigger the trophy award sequence - called by the third/final judge. Animation event
    {
        yield return new WaitForSeconds(1f);
        StartCoroutine(runwayManagerScript.TrophySequence());
    }

}
