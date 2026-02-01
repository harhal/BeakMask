using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Get;
    public delegate void HighlightTarget(Coursor coursor);
    public event HighlightTarget OnHighlightTarget;
    
    struct InteractionFocus
    {
        public Interactive obj;
        public float sinceChanged;
    }
    struct ToolInfo
    {
        public Interactive source;
        public Coursor coursor;
    }

    private InteractionFocus focus = new InteractionFocus(){obj = null, sinceChanged = 0};
    private ToolInfo currentTool = new ToolInfo(){source = null, coursor = null};

    [SerializeField]
    private LayerMask HandLayer;

    [SerializeField]
    private LayerMask ItemMoveLayer;

    [SerializeField]
    private LayerMask ToolApplyLayer;

    private void Awake()
    {
        Get = this;
    }

    private void OnCoursor(InputValue input)
    {
        Vector2 coursorLocation = input.Get<Vector2>();

        Ray coursorRay = CameraStatic.get.ScreenPointToRay(new Vector3(coursorLocation.x, coursorLocation.y, 0));

        LayerMask castMask = new LayerMask();

        switch (currentTool.coursor)
        {
            case null:
                castMask = HandLayer;
            break;
            case Coursor:
                castMask = ItemMoveLayer;
                var itemPosZ = currentTool.coursor.transform.position.z;
                currentTool.coursor.transform.position = new Vector3(coursorRay.origin.x, coursorRay.origin.y, itemPosZ);
            break;
            default:
            break;
        }
        
        var hit = Physics2D.Raycast(coursorRay.origin, coursorRay.direction, CameraStatic.get.farClipPlane, castMask);

        var interactive = hit.collider?.GetComponent<Interactive>();
        if (focus.obj == interactive)
        {
            focus.sinceChanged += Time.deltaTime;
        }
        else
        {
            if (focus.obj != null)
            {
                focus.obj.OnHoverEnds(focus.sinceChanged);
            }
            if (interactive != null)
            {
                interactive.OnHoverStarts();
            }
            focus = new InteractionFocus(){obj = interactive, sinceChanged = 0};
        }
        if (interactive != null)
        {
            interactive.OnHoverHold(focus.sinceChanged);
        }
    }

    private void OnPress(InputValue input)
    {
        switch (currentTool.coursor)
        {
            case null:
                if (focus.obj == null)
                {
                    return;
                }

                if (focus.obj is Draggable)
                {
                    var toolSource = focus.obj as Draggable;
                    currentTool = new ToolInfo(){source = toolSource, coursor = toolSource.GetTool()};
                    OnHighlightTarget.Invoke(currentTool.coursor);
                    return;
                }

                focus.obj.OnClick();
            break;
            case Coursor:
            break;
            default:
            break;
        }
    }

    private void OnRelease(InputValue input)
    {
            Debug.Log(focus.obj);
        switch (currentTool.source)
        {
            case null:
            break;
            case Reagent reagent:
                if (focus.obj is Container)
                {
                    var target = focus.obj as Container;
                    target.OnRelease(currentTool.coursor);
                }
                OnHighlightTarget.Invoke(null);
                break;
            default:
            break;
        }

        (currentTool.source as Draggable)?.ReturnTool();
        currentTool = new ToolInfo(){source = null, coursor = null};

    }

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

internal class InteractiveBase
{
}