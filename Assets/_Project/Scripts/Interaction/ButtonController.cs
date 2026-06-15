using System;
using UnityEngine;

public class ButtonController : InteractableBase
{
    public string buttonId;
    public string puzzleIdToSolveDirectly;
    public AlarmSequencePuzzle alarmPuzzle;
    public Transform buttonTransform;
    public Vector3 pressedOffset = new Vector3(0f, -0.08f, 0f);
    public float feedbackDuration = 0.15f;

    public event Action<ButtonController> OnButtonPressed;

    private Vector3 initialLocalPosition;
    private float feedbackRemaining;
    private bool hasPressed;

    private void Awake()
    {
        if (buttonTransform == null)
        {
            buttonTransform = transform;
        }

        initialLocalPosition = buttonTransform.localPosition;
    }

    private void Update()
    {
        if (buttonTransform == null || feedbackRemaining <= 0f)
        {
            return;
        }

        feedbackRemaining -= Time.deltaTime;
        if (feedbackRemaining <= 0f)
        {
            buttonTransform.localPosition = initialLocalPosition;
        }
    }

    public void Press()
    {
        if (oneShot && hasPressed)
        {
            return;
        }

        hasPressed = true;
        ShowPressedFeedback();

        if (alarmPuzzle != null)
        {
            alarmPuzzle.SubmitButton(buttonId);
        }

        if (!string.IsNullOrEmpty(puzzleIdToSolveDirectly))
        {
            if (GameManager.Instance == null)
            {
                Debug.LogWarning(
                    "ButtonController cannot solve a puzzle because GameManager.Instance is null.",
                    this);
            }
            else
            {
                GameManager.Instance.SolvePuzzle(puzzleIdToSolveDirectly);
            }
        }

        if (OnButtonPressed != null)
        {
            OnButtonPressed(this);
        }
    }

    protected override void OnInteract(GameObject interactor)
    {
        Press();
    }

    private void ShowPressedFeedback()
    {
        if (buttonTransform == null)
        {
            return;
        }

        buttonTransform.localPosition = initialLocalPosition + pressedOffset;
        feedbackRemaining = Mathf.Max(0.01f, feedbackDuration);
    }
}
