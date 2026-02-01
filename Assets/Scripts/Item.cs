


using Unity.VisualScripting;
using UnityEngine;

public class Item : Draggable
{
    [SerializeField]
    private Coursor ToolPrototype;
    private SpriteRenderer ownRenderer;
    private SpriteRenderer[] childRenderers;

    [SerializeField]
    private GameObject PassChild;

    internal override void Awake()
    {
        base.Awake();
        ownRenderer = GetComponent<SpriteRenderer>();
        if (PassChild != null)
        {
            childRenderers = PassChild?.GetComponentsInChildren<SpriteRenderer>();
        }
        else
        {
            childRenderers = new SpriteRenderer[0];
        }
    }

    public override Coursor GetTool()
    {
        Coursor newCoursor = GameObject.Instantiate<Coursor>(ToolPrototype, transform);
        var coursorRenderer = newCoursor.GetComponent<SpriteRenderer>();
        coursorRenderer.sprite = ownRenderer.sprite;
        coursorRenderer.sortingLayerName = "Coursor";
        foreach (var r in childRenderers)
        {
            r.sortingLayerName = "Coursor";
        }
        newCoursor.source = this;
        newCoursor.transform.position = transform.position;
        if (PassChild != null)
        {
            PassChild.transform.parent = newCoursor.transform;
        }
        coursor = new ToolSetup(){obj = newCoursor, defaultTransform = newCoursor.transform};
        ownRenderer.enabled = false;
        return newCoursor;
    }

    public override void ReturnTool()
    {
        ownRenderer.enabled = true;
        if (PassChild != null)
        {
            PassChild.transform.parent = transform;
            PassChild.transform.position = transform.position;
            foreach (var r in childRenderers)
            {
                r.sortingLayerName = ownRenderer.sortingLayerName;
            }
        }
        GameObject.Destroy(coursor.obj.gameObject);
    }
}