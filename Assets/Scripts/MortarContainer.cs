using System.Linq;
using UnityEngine;

public enum RecipeStep
{
    Base,
    FirstPart,
    SecondPart,
    Done
}


public struct Recipe
{
    public ReagentType Base;
    public ReagentStats Stats;
    public RecipeStep Step;
}

class MortarContainer: Container
{
    [SerializeField]
    private MortarActive activePart;

    private Recipe recipe = new Recipe();

    internal override void Awake()
    {
        base.Awake();

        PlayerController.Get.OnHighlightTarget += OnHighlightTarget;
    }

    void OnHighlightTarget(Coursor coursor)
    {
        if (!enabled)
        {
            UpdateHighlight(false);
            return;
        }

        var reagent = coursor?.source as Reagent;
        if (reagent == null)
        {
            UpdateHighlight(false);
            return;
        }

        switch (recipe.Step)
        {
            case RecipeStep.Base:
                UpdateHighlight(reagent.type != ReagentType.Catalist && reagent.type != ReagentType.Effective);
            break;
            case RecipeStep.FirstPart:
                UpdateHighlight(reagent.type == ReagentType.Effective);
            break;
            case RecipeStep.SecondPart:
                bool bPremiumBase = recipe.Base == ReagentType.LiquidBasePremium || recipe.Base == ReagentType.MassBasePremium;
                UpdateHighlight(reagent.type == ReagentType.Catalist || bPremiumBase && reagent.type == ReagentType.Effective);
            break;
            case RecipeStep.Done:
                UpdateHighlight(false);
            break;
        }
    }
    
    public override void OnRelease(Coursor coursor = null)
    {
        var reagent = coursor?.source as Reagent;
        if (reagent == null)
        {
            return;
        }
        switch (recipe.Step)
        {
            case RecipeStep.Base:
                reagent.Consume(1);
                recipe.Base = reagent.type;
                recipe.Step = RecipeStep.FirstPart;
                Debug.Log(recipe.Base);
            break;
            case RecipeStep.FirstPart:
                reagent.Consume(1);
                activePart.enabled = true;
                enabled = false;
                recipe.Step = RecipeStep.SecondPart;
                Debug.Log(recipe.Step);
            break;
            case RecipeStep.SecondPart:
            reagent.Consume(1);
                activePart.enabled = true;
                enabled = false;
                recipe.Step = RecipeStep.Done;
                Debug.Log(recipe.Step);
            break;
            case RecipeStep.Done:
                recipe.Step = RecipeStep.Base;
                Debug.Log(recipe.Step);
            break;
        }
    }
}