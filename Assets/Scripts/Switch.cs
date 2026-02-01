using UnityEngine;

class Switch: Interactive
{
    [SerializeField]
    GameObject[] EnableOnClick;

    [SerializeField]
    GameObject[] DisableOnClick;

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
        foreach (var obj in EnableOnClick)
        {
            obj.SetActive(true);
        }
        foreach (var obj in DisableOnClick)
        {
            obj.SetActive(false);
        }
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