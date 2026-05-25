using SessionSurvival.Domain.Enums;

namespace SessionSurvival.Domain.ValueObjects;

public sealed record CardEffect
{
    public TargetType Target { get; private init; }
    public EffectType Type { get; private init; }
    public int Value { get; private init; }
    public StatusType? Status { get; private init; }

    private CardEffect() { }

    private CardEffect(TargetType target, EffectType type, int value)
    {
        Target = target;
        Type = type;
        Value = value;
        Status = null;
    }

    private CardEffect(TargetType target, StatusType status, int value)
    {
        Target = target;
        Type = EffectType.ApplyStatus;
        Status = status;
        Value = value;
    }

    public static CardEffect Create(TargetType target, EffectType type, int value)
    {
        if (value < 0) throw new System.ArgumentException("Value must be positive.");
        return new CardEffect(target, type, value);
    }

    public static CardEffect CreateStatus(TargetType target, StatusType status, int value)
    {
        if (value < 0) throw new System.ArgumentException("Value must be positive.");
        return new CardEffect(target, status, value);
    }
}