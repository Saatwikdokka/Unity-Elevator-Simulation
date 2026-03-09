using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    // central dispatcher for all elevator requests
    public static ElevatorManager Instance;

    public ElevatorController[] elevators;

    void Awake()
    {
        Instance = this;
    }

    public void RequestElevator(int floor, bool goingUp, bool isLeftSide)
    {
        Debug.Log("Request received for floor " + floor);

        ElevatorController bestElevator = null;
        float bestDistance = float.MaxValue;

        // pass 1: prefer idle elevators or those already moving in same direction
        foreach (var elevator in elevators)
        {
            bool directionMatch =
                elevator.IsIdle() ||
                (goingUp && elevator.direction == 1) ||
                (!goingUp && elevator.direction == -1);

            if (!directionMatch) continue;

            float distance = Mathf.Abs(elevator.CurrentFloor - floor);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestElevator = elevator;
            }
        }

        // pass 2: fallback to nearest elevator
        if (bestElevator == null)
        {
            foreach (var elevator in elevators)
            {
                float distance = Mathf.Abs(elevator.CurrentFloor - floor);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestElevator = elevator;
                }
            }
        }

        // pass 3: small preference between left/right elevators
        foreach (var elevator in elevators)
        {
            float distance = Mathf.Abs(elevator.CurrentFloor - floor);

            if (Mathf.Approximately(distance, bestDistance))
            {
                if (isLeftSide && elevator.name.Contains("A"))
                    bestElevator = elevator;

                if (!isLeftSide && elevator.name.Contains("B"))
                    bestElevator = elevator;
            }
        }

        if (bestElevator != null)
        {
            Debug.Log("Chosen elevator: " + bestElevator.name);
            bestElevator.AddRequest(floor);
        }
    }

    // --- UI Test Panel functions ---

    public void UI_G_Left_Up() { RequestElevator(0, true, true); }
    public void UI_G_Right_Up() { RequestElevator(0, true, false); }

    public void UI_F1_Left_Up() { RequestElevator(1, true, true); }
    public void UI_F1_Left_Down() { RequestElevator(1, false, true); }
    public void UI_F1_Right_Up() { RequestElevator(1, true, false); }
    public void UI_F1_Right_Down() { RequestElevator(1, false, false); }

    public void UI_F2_Left_Up() { RequestElevator(2, true, true); }
    public void UI_F2_Left_Down() { RequestElevator(2, false, true); }
    public void UI_F2_Right_Up() { RequestElevator(2, true, false); }
    public void UI_F2_Right_Down() { RequestElevator(2, false, false); }

    public void UI_F3_Left_Down() { RequestElevator(3, false, true); }
    public void UI_F3_Right_Down() { RequestElevator(3, false, false); }
}