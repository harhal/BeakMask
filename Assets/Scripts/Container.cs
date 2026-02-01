using UnityEngine;

public class Container : Interactive
{
    public override void OnHoverStarts(Coursor coursor) 
    {
        base.OnHoverStarts(coursor);
    }

    public override void OnHoverHold(float duration, Coursor coursor)
    {
        base.OnHoverHold(duration, coursor);
    }

    public override void OnHoverEnds(float duration, Coursor coursor)
    {
        base.OnHoverEnds(duration, coursor);
    }

    public override void OnClick(Coursor coursor)
    {
        base.OnClick(coursor);
    }

    public override void OnHold(float duration, Coursor coursor)
    {
        base.OnHold(duration, coursor);
    }
    
    public override void OnRelease(Coursor coursor)
    {
        base.OnRelease(coursor);
    }
}
