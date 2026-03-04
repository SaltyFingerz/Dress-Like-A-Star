using BCIEssentials.LSLFramework;
using BCIEssentials.Selection;
using BCIEssentials.Stimulus.Collections;
using UnityEngine;

[RequireComponent(typeof(StimulusPresenterCollection))]
public class ThresholdStimulusPresenterCollectionSelector : SelectionBehaviour
{
    [SerializeField]
    private StimulusPresenterCollection _target;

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

            if (confirmationCount >= confirmationsRequired)
            {
                Debug.Log($"CONFIRMED selection {index} ({confidence})");
                _target.LatestSubset[index].Select();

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