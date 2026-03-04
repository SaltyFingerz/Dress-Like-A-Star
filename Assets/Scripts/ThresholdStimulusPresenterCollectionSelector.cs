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

    private void Reset()
    {
        if (!_target)
            _target = GetComponent<StimulusPresenterCollection>();
    }

    private void Start()
    {
        if (!_target)
            _target = GetComponent<StimulusPresenterCollection>();
    }

    public override void OnPrediction(Prediction prediction)
    {
        int index = prediction.Index;

        // IMPORTANT: confirm your Prediction class has this:
        float[] probabilities = prediction.Probabilities;

        float confidence = probabilities[index];

        if (confidence >= confidenceThreshold)
        {
            Debug.Log($"Accepted selection {index} (confidence: {confidence})");
            _target.LatestSubset[index].Select();
        }
        else
        {
            Debug.Log($"Rejected selection {index} (confidence: {confidence})");
        }
    }
}