using UnityEngine;

public enum ReagentType
{
    LiquidBase,
    MassBase,
    LiquidBasePremium,
    MassBasePremium,
    Catalist,
    Effective
}

public struct ReagentStats
{
    float Holds;
    float Cools;
    float Calms;
    float Blood;
    float Bile;
    float Rot;
    float Reflux;
}


public class Reagent: Item
{
    [SerializeField]
    public ReagentType type;

    [SerializeField]
    public ReagentStats effect;

    public void Consume(int amount)
    {
        
    }
}