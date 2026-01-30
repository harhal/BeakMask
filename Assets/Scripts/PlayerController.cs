using UnityEngine;
using UnityEngine.InputSystem;

enum action
{
    None,
    ItemDrag,
    Tool
}

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private string moveActionName = "Move";
    [SerializeField]
    private string pressActionName = "Press";

    [SerializeField]
    private string coursorActionName = "Coursor";

    [SerializeField]
    private string powerActionName = "Power";

    [SerializeField]
    private string powerVActionName = "PowerV";

    public PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction pressAction;
    private InputAction coursorAction;
    private InputAction powerAction;
    private InputAction powerVAction;

    private action currentAction = action.None;

    // private void Awake()
    // {
    //     playerInput = GetComponent<PlayerInput>();
    //     playerInput.onActionTriggered += ReadAction;
    //     moveAction = playerInput.currentActionMap.FindAction(moveActionName);
    //     pressAction = playerInput.currentActionMap.FindAction(pressActionName);
    //     pressAction = playerInput.currentActionMap.FindAction(coursorActionName);
    //     pressAction = playerInput.currentActionMap.FindAction(powerActionName);
    //     pressAction = playerInput.currentActionMap.FindAction(powerVActionName);
    // }

    // private void ReadAction(InputAction.CallbackContext context)
    // {
    //     switch (currentAction)
    //     {
    //         case action.None:
    //             if (context.action == pressAction)
    //             {
    //                 playerInput.
    //             }
    //             break;
    //         case action.ItemDrag:
    //             break;
    //         case action.Tool:
    //             break;
    //     }
    // }
}
