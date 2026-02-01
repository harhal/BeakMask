using UnityEngine;

public class Draggable : Interactive
{
    [SerializeField]
    private Coursor assignedToolObject;

    internal struct ToolSetup
    {
        public Coursor obj;
        public Transform defaultTransform;
    }

    internal ToolSetup coursor;

    internal override void Awake()
    {
        base.Awake();
        if (assignedToolObject == null)
        {
            assignedToolObject = GetComponent<Coursor>();
        }
        coursor = new ToolSetup(){obj = assignedToolObject, defaultTransform = assignedToolObject?.transform ? assignedToolObject?.transform : transform};
    }

    public override void OnHoverStarts(Coursor coursor = null) 
    {
        base.OnHoverStarts(coursor);
    }

    public override void OnHoverHold(float duration, Coursor coursor = null)
    {
        base.OnHoverHold(duration, coursor);
    }

    public override void OnHoverEnds(float duration, Coursor coursor = null)
    {
        base.OnHoverEnds(duration, coursor);
    }

    public override void OnClick(Coursor coursor = null)
    {
        base.OnClick(coursor);
    }

    public override void OnHold(float duration, Coursor coursor = null)
    {
        base.OnHold(duration, coursor);
    }
    
    public override void OnRelease(Coursor coursor = null)
    {
        base.OnRelease(coursor);
    }

    public virtual Coursor GetTool()
    {
        return coursor.obj;
    }

    public virtual void ReturnTool()
    {
        //return coursor.obj.transform = coursor.obj.defaultTransform;
    }
}
