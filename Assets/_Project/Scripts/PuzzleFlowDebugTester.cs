using UnityEngine;

public class PuzzleFlowDebugTester : MonoBehaviour
{
    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(20, 20, 420, 430), GUI.skin.box);

        GUILayout.Label("Puzzle Flow Debug Tester");

        GUILayout.Space(10);

        if (GameManager.Instance == null)
        {
            GUILayout.Label("GameManager: NOT FOUND");
        }
        else
        {
            GUILayout.Label("Game State: " + GameManager.Instance.CurrentGameState);
            GUILayout.Label("Is Success: " + GameManager.Instance.IsSuccess);
            GUILayout.Label("Solved Puzzle Count: " + GameManager.Instance.SolvedPuzzleCount);
        }

        if (TimerManager.Instance == null)
        {
            GUILayout.Label("TimerManager: NOT FOUND");
        }
        else
        {
            GUILayout.Label("Remaining Time: " + Mathf.CeilToInt(TimerManager.Instance.RemainingTime));
            GUILayout.Label("Used Time: " + Mathf.CeilToInt(TimerManager.Instance.UsedTime));
        }

        if (ObjectiveManager.Instance == null)
        {
            GUILayout.Label("ObjectiveManager: NOT FOUND");
        }
        else
        {
            GUILayout.Label("Objective: " + ObjectiveManager.Instance.CurrentObjectiveText);
        }

        if (ResultManager.Instance == null)
        {
            GUILayout.Label("ResultManager: NOT FOUND");
        }
        else
        {
            GUILayout.Label("Last Score: " + ResultManager.Instance.LastScore);
            GUILayout.Label("Result: " + ResultManager.Instance.LastResultText);
        }

        GUILayout.Space(15);

        if (GUILayout.Button("1. Solve PowerPuzzle"))
        {
            GameManager.Instance.SolvePuzzle("PowerPuzzle");
        }

        if (GUILayout.Button("2. Solve AlarmPuzzle"))
        {
            GameManager.Instance.SolvePuzzle("AlarmPuzzle");
        }

        if (GUILayout.Button("3. Solve PasswordPuzzle"))
        {
            GameManager.Instance.SolvePuzzle("PasswordPuzzle");
        }

        if (GUILayout.Button("4. Escape Success"))
        {
            GameManager.Instance.EscapeSuccess();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Test Wrong Order: PasswordPuzzle First"))
        {
            GameManager.Instance.SolvePuzzle("PasswordPuzzle");
        }

        GUILayout.EndArea();
    }
}