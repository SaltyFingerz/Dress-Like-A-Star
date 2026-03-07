using System.Collections;
using UnityEngine;
using BCIEssentials.Behaviours.Trials;

public class MySSVEPTrialBehaviour : SSVEPTrialBehaviour
{
    public float InterTrialDelay = 5f;
    private bool selectionMade = false;

    [SerializeField]
    private ThresholdStimulusPresenterCollectionSelector _selector;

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
                selectionMade = false;
                
                // Reset selector for new trial
                if (_selector != null) _selector.ResetForNewTrial();
                
                yield return RunTrialSegment(segmentDuration);

                if (selectionMade)
                {
                    CleanUp(); // stop flicker
                    yield return new WaitForSeconds(InterTrialDelay); // give the user a break between trials
                    SetUp();   // restart flicker
                }
            }
        }
    }

    public void OnSelectionMade() //detect when a selection is made, called by ThresholdStimulusPresenterCollectionSelector, to stop receiving predictions until next trial.
    {
        selectionMade = true;
    }
}
