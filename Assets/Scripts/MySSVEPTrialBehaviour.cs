using System.Collections;
using UnityEngine;
using BCIEssentials.Behaviours.Trials;

public class MySSVEPTrialBehaviour : SSVEPTrialBehaviour
{
    public float InterTrialDelay = 3f;

    protected override IEnumerator Run()
    {
        WaitForSeconds segmentDuration = new(EpochLength + InterEpochInterval);

        if (HasTrainingTarget)
        {
            for (int i = 0; i < TrainingEpochCount; i++)
                yield return RunTrialSegment(segmentDuration);
        }
        else
        {
            while (true)
            {
                yield return RunTrialSegment(segmentDuration);

                CleanUp(); // stop flicker
                yield return new WaitForSeconds(InterTrialDelay); //give the user a break between trials
                SetUp();   // restart flicker
            }
        }
    }
}
