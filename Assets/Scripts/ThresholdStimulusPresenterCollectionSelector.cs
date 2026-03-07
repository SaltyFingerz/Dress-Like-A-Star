using BCIEssentials.LSLFramework;
using BCIEssentials.Selection;
using BCIEssentials.Stimulus.Collections;
using UnityEngine;

[RequireComponent(typeof(StimulusPresenterCollection))]
public class ThresholdStimulusPresenterCollectionSelector : SelectionBehaviour
{
    //applied to the StimulusPresenterCollection game object in the Treehouse scene.
    //Selects the corresponding stimulus if the confidence is above a certain threshold for a certain number of consecutive predictions.
    //It also prevents multiple selections within the same trial.
    [SerializeField]
    private StimulusPresenterCollection _target;

    [SerializeField]
    private MySSVEPTrialBehaviour _trialBehaviour;

    [Range(0f, 1f)]
    public float confidenceThreshold = 0.65f;

    public int confirmationsRequired = 2;

    private int lastIndex = -1;
    private int confirmationCount = 0;
    private bool hasSelectedThisTrial = false;

    private void Reset()
    {
        if (!_target)
            _target = GetComponent<StimulusPresenterCollection>();
    }

    public override void OnPrediction(Prediction prediction)
    {
        // Ignore all predictions if we've already made a selection this trial
        if (hasSelectedThisTrial)
        {
            Debug.Log("Selection already made this trial, ignoring prediction");
            return;
        }

        int index = prediction.Index;
        float confidence = prediction.Probabilities[index];

        Debug.Log($"Prediction index: {index}, confidence: {confidence:F2}, threshold: {confidenceThreshold}");

        if (confidence >= confidenceThreshold)
        {
            if (index == lastIndex)
            {
                confirmationCount++;
            }
            else
            {
                lastIndex = index;
                confirmationCount = 1;
            }

            Debug.Log($"Index {index} confirmation count: {confirmationCount}/{confirmationsRequired}");

            if (confirmationCount >= confirmationsRequired)
            {
                Debug.Log($"CONFIRMED selection {index} ({confidence})");

                // Mark that selection has been made - prevents further selections
                hasSelectedThisTrial = true;

                // Reset counters
                confirmationCount = 0;
                lastIndex = -1;

                // Notify trial behaviour that selection was made
                if (_trialBehaviour != null)
                    _trialBehaviour.OnSelectionMade();

                // Perform the selection
                _target.LatestSubset[index].Select();
            }
        }
        else
        {
            confirmationCount = 0;
            lastIndex = -1;
        }
    }

    public void ResetForNewTrial()
    {
        hasSelectedThisTrial = false;
        confirmationCount = 0;
        lastIndex = -1;
        Debug.Log("Selector reset for new trial");
    }
}