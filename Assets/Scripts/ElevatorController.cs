using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ElevatorController : MonoBehaviour
{
    public int CurrentFloor = 0;
    public float speed = 2f;

    // floor sensors define exact stop positions
    public Transform[] floorSensors;

    // digital display above the elevator
    public TextMeshPro floorDisplay;

    Queue<int> requests = new Queue<int>();

    public bool isMoving = false;
    public int direction = 0; // -1 down, 0 idle, 1 up

    BoxCollider2D col;
    bool isStopping = false;

    void Start()
    {
        col = GetComponent<BoxCollider2D>();

        // detect starting floor from position
        CurrentFloor = Mathf.RoundToInt(transform.position.y / 3f);

        UpdateFloorDisplay();
    }

    public void AddRequest(int floor)
    {
        if (!requests.Contains(floor))
        {
            Debug.Log(name + " received request for floor " + floor);
            requests.Enqueue(floor);
        }
    }

    public bool IsIdle()
    {
        return requests.Count == 0;
    }

    void Update()
    {
        if (requests.Count == 0 || isStopping)
        {
            isMoving = false;
            direction = 0;
            return;
        }

        int targetFloor = requests.Peek();

        float targetY = floorSensors[targetFloor].position.y + col.bounds.extents.y;

        Vector3 targetPosition = new Vector3(
            transform.position.x,
            targetY,
            transform.position.z
        );

        if (targetFloor > CurrentFloor)
            direction = 1;
        else if (targetFloor < CurrentFloor)
            direction = -1;

        isMoving = true;

        float distance = Vector3.Distance(transform.position, targetPosition);

        // slow down slightly near the floor for smoother stopping
        float currentSpeed = (distance < 1.5f) ? speed * 0.5f : speed;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            currentSpeed * Time.deltaTime
        );

        if (distance < 0.01f)
        {
            CurrentFloor = targetFloor;

            Debug.Log(name + " reached floor " + CurrentFloor);

            UpdateFloorDisplay();

            StartCoroutine(FloorStop());
        }
    }

    IEnumerator FloorStop()
    {
        isStopping = true;

        // small pause like real elevators
        yield return new WaitForSeconds(1f);

        // reset all buttons belonging to this floor
        CallButton[] buttons = FindObjectsByType<CallButton>(FindObjectsSortMode.None);

        foreach (var b in buttons)
        {
            if (b.floor == CurrentFloor)
                b.ResetButton();
        }

        requests.Dequeue();
        isStopping = false;
    }

    void UpdateFloorDisplay()
    {
        if (floorDisplay == null) return;

        floorDisplay.text = (CurrentFloor == 0) ? "G" : CurrentFloor.ToString();
    }
}