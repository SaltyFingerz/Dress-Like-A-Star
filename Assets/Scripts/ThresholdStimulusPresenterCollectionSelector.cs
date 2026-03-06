using BCIEssentials.LSLFramework;
using BCIEssentials.Selection;
using BCIEssentials.Stimulus.Collections;
using UnityEngine;

[RequireComponent(typeof(StimulusPresenterCollection))]
public class ThresholdStimulusPresenterCollectionSelector : SelectionBehaviour
{
    [SerializeField]
    private StimulusPresenterCollection _target;

    [SerializeField]
    private MySSVEPTrialBehaviour _trialBehaviour;

    [Range(0f, 1f)]
    public float confidenceThreshold = 0.65f;

    public int confirmationsRequired = 2;

    private int lastIndex = -1;
    private int confirmationCount = 0;

    private void Reset()
    {
        if (!_target)
            _target = GetComponent<StimulusPresenterCollection>();
    }

    public override void OnPrediction(Prediction prediction)
    {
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
                _target.LatestSubset[index].Select();

                // Notify trial behaviour that selection was made
                if (_trialBehaviour != null)
                    _trialBehaviour.OnSelectionMade();

                // reset after selection
                confirmationCount = 0;
                lastIndex = -1;
            }
        }
        else
        {
            confirmationCount = 0;
            lastIndex = -1;
        }
    }
}