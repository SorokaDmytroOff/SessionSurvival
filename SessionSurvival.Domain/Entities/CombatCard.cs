using SessionSurvival.Domain.Enums;
using SessionSurvival.Domain.ValueObjects;
using System.Runtime.InteropServices;

namespace SessionSurvival.Domain.Entities;

public sealed class CombatCard
{
    public Guid Id { get; private set; }
    public Card Template { get; private set; }
    public int PlayCount { get; private set; }
    public int CurrentCost { get; private set; }

    private readonly Dictionary<EffectType, int> _localModifiers = new();

    private CombatCard(Guid id, Card template)
    {
        Id = id;
        Template = template;
        CurrentCost = template.Cost;
        PlayCount = 0;
    }

    public static CombatCard Create(Card template)
    {
        if (template == null) throw new ArgumentNullException(nameof(template));
        return new CombatCard(Guid.NewGuid(), template);
    }

    public void RecordPlay()
    {
        PlayCount++;
    }

    public void AddLocalModifier(EffectType effectType, int bonusValue)
    {
        CollectionsMarshal.GetValueRefOrAddDefault(_localModifiers, effectType, out _) += bonusValue;
    }

    public int GetCalculatedEffectValue(CardEffect effect)
    {
        int finalValue = effect.Value;
        if (_localModifiers.TryGetValue(effect.Type, out int localBonus))
            finalValue += localBonus;
        return finalValue;
    }
}