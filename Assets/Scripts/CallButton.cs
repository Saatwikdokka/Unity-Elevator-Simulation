using UnityEngine;
using UnityEngine.UI;

public class CallButton : MonoBehaviour
{
    public int floor;
    public bool goingUp;
    public bool isLeftSide;

    SpriteRenderer sprite;
    Image uiImage;

    Color defaultColor;

    void Start()
    {
        // Supports both world buttons and UI buttons
        sprite = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();

        if (sprite != null)
            defaultColor = sprite.color;
        else if (uiImage != null)
            defaultColor = uiImage.color;
    }

    void OnMouseDown()
    {
        PressButton();
    }

    public void PressButton()
    {
        // visual feedback when button is pressed
        if (sprite != null)
            sprite.color = Color.red;

        if (uiImage != null)
            uiImage.color = Color.red;

        if (ElevatorManager.Instance != null)
            ElevatorManager.Instance.RequestElevator(floor, goingUp, isLeftSide);
    }

    public void ResetButton()
    {
        if (sprite != null)
            sprite.color = defaultColor;

        if (uiImage != null)
            uiImage.color = defaultColor;
    }
}