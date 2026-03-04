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
                // Ensure everything starts clean
                CleanUp();  // hide all previous flickers

                // Prepare next trial
                SetUp();    // shows all stimuli for this trial

                // small pre-stimulus settling
                yield return new WaitForSeconds(0.5f);

                // run one epoch
                yield return RunTrialSegment(segmentDuration);

                // hide all stimuli
                CleanUp();

                // pause before next trial
                yield return new WaitForSeconds(InterTrialDelay);
            }
        }
    }
}
