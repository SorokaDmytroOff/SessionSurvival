using SessionSurvival.Domain.Enums;
using SessionSurvival.Domain.ValueObjects;

namespace SessionSurvival.Domain.Entities;

public sealed class Card
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Cost { get; private set; }

    public UnlockMethod UnlockMethod { get; private set; }
    public int UnlockValue { get; private set; }

    private readonly List<CardEffect> _effects = new();
    public IReadOnlyCollection<CardEffect> Effects => _effects.AsReadOnly();

    private Card()
    {
        Name = null!;
        Description = null!;
    }

    private Card(Guid id, string name, string description, int cost, UnlockMethod unlockMethod, int unlockValue, List<CardEffect> effects)
    {
        Id = id;
        Name = name;
        Description = description;
        Cost = cost;
        UnlockMethod = unlockMethod;
        UnlockValue = unlockValue;
        _effects = effects;
    }

    public static Card Create(string name, string description, int cost, UnlockMethod unlockMethod, int unlockValue, List<CardEffect> effects)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Card name required.", nameof(name));
        if (cost < 0) throw new ArgumentException("Cost cannot be negative.", nameof(cost));
        if (effects == null || effects.Count == 0) throw new ArgumentException("Card needs effects.");

        return new Card(Guid.NewGuid(), name, description, cost, unlockMethod, unlockValue, effects);
    }
}