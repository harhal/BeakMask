using UnityEngine;
using UnityEngine.Rendering;

public class Interactive : MonoBehaviour
{
    [SerializeField]
    SpriteRenderer sRenderer = null;

    internal virtual void Awake()
    {  
        if (sRenderer == null)
        {
            sRenderer = GetComponent<SpriteRenderer>();
        }
    }
    public virtual void OnHoverStarts(Coursor coursor = null)
    {
        UpdateHighlight(true);
    }

    public virtual void OnHoverHold(float duration, Coursor coursor = null)
    {
    }

    public virtual void OnHoverEnds(float duration, Coursor coursor = null)
    {
        UpdateHighlight(false);
    }

    public virtual void OnClick(Coursor coursor = null)
    {
        UpdateHighlight(false);
    }

    public virtual void OnHold(float duration, Coursor coursor = null)
    {
    }
    
    public virtual void OnRelease(Coursor coursor = null)
    {
    }

    public void UpdateHighlight(bool bHighlight)
    {
        if (sRenderer == null)
        {
            return;
        }

        if (bHighlight)
            sRenderer.material.EnableKeyword("_HIGHLIGHT");
        else
            sRenderer.material.DisableKeyword("_HIGHLIGHT");
    }
}