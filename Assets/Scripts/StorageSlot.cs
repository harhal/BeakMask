using UnityEngine;

public class StorageSlot : Container
{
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
}
