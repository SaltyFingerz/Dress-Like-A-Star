using System.Collections;
using UnityEngine;

public class JudgingSequenceHandler : MonoBehaviour
{
    public Animator nextJudgeAnim;
    public GameObject runwayManager;


    public IEnumerator triggerScore()
    { 
        runwayManager.GetComponent<RunwayManagerScript>().PlayDrumRoll();
        yield return new WaitForSeconds(2f);
        nextJudgeAnim.SetTrigger("Score");
        yield return new WaitForSeconds(1f);
        runwayManager.GetComponent<RunwayManagerScript>().PlayApplause();
    }

    public IEnumerator triggerTrophy()
    {
        yield return new WaitForSeconds(2);
        print("trophy selection"); 
    }
}
