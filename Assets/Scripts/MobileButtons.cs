using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButttons : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ButtonType
    {
        Left,
        Right,
        Jump
    }
    
    public ButtonType buttonType;
    public PlayerMovement playerMovement;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (buttonType == ButtonType.Left)
        {
            playerMovement.SetMoveLeft(true);
        }
        else if (buttonType == ButtonType.Right)
        {
            playerMovement.SetMoveRight(true);
        }
        else if (buttonType == ButtonType.Jump)
        {
            playerMovement.Jump();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ReleaseMovementButton();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ReleaseMovementButton();
    }

    void ReleaseMovementButton()
    {
        if (buttonType == ButtonType.Left)
        {
            playerMovement.SetMoveLeft(false);
        }
        else if (buttonType == ButtonType.Right)
        {
            playerMovement.SetMoveRight(false);
        }
    }
}
