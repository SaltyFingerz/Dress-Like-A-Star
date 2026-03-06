using System.Collections;
using UnityEngine;

public class JudgingSequenceHandler : MonoBehaviour
{
    public Animator nextJudgeAnim;
    public GameObject runwayManager;
    private RunwayManagerScript runwayManagerScript;

    private void Start()
    {
        runwayManagerScript = runwayManager.GetComponent<RunwayManagerScript>();
    }

    public IEnumerator triggerScore()
    { 
        runwayManagerScript.PlayDrumRoll();
        yield return new WaitForSeconds(2f);
        nextJudgeAnim.SetTrigger("Score");
        yield return new WaitForSeconds(1f);
        runwayManagerScript.PlayApplause();
    }

    public IEnumerator triggerTrophy()
    {
        yield return new WaitForSeconds(1f);
        StartCoroutine(runwayManagerScript.TrophySequence());
    }

}
