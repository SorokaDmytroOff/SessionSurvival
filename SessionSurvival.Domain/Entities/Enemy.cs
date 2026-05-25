using System;
using System.Collections.Generic;
using SessionSurvival.Domain.Enums;
using SessionSurvival.Domain.Interfaces;
using SessionSurvival.Domain.ValueObjects;

namespace SessionSurvival.Domain.Entities;

public sealed class Enemy : ITargetable
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public int BaseDamage { get; private set; }
    public int CurrentProgress { get; private set; }
    public int Armor { get; private set; }

    private readonly Dictionary<StatusType, int> _activeStatuses = new();
    public IReadOnlyDictionary<StatusType, int> ActiveStatuses => _activeStatuses;

    private readonly List<CardEffect> _currentIntent = new();
    public IReadOnlyCollection<CardEffect> CurrentIntent => _currentIntent.AsReadOnly();

    private Enemy()
    {
        Name = null!;
    }

    private Enemy(Guid id, string name, int maxProgress, int baseDamage)
    {
        Id = id;
        Name = name;
        CurrentProgress = maxProgress;
        BaseDamage = baseDamage;
        Armor = 0;
    }

    public static Enemy Create(string name, int maxProgress, int baseDamage)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required.");
        return new Enemy(Guid.NewGuid(), name, maxProgress, baseDamage);
    }

    public void SetIntent(List<CardEffect> intentEffects)
    {
        _currentIntent.Clear();
        _currentIntent.AddRange(intentEffects ?? throw new ArgumentNullException(nameof(intentEffects)));
    }

    public void ClearIntent() => _currentIntent.Clear();

    public void ApplyStatus(StatusType status, int value)
    {
        System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(_activeStatuses, status, out _) += value;
    }

    public void ApplyEffect(EffectType effectType, int value)
    {
        switch (effectType)
        {
            case EffectType.DealDamage:
                if (Armor >= value)
                {
                    Armor -= value;
                }
                else
                {
                    int remainingDamage = value - Armor;
                    Armor = 0;
                    CurrentProgress -= remainingDamage;
                }
                if (CurrentProgress < 0) CurrentProgress = 0;
                break;

            case EffectType.LoseHp:
                CurrentProgress -= value;
                if (CurrentProgress < 0) CurrentProgress = 0;
                break;

            case EffectType.Heal:
                CurrentProgress += value;
                break;

            case EffectType.GainArmor:
                Armor += value;
                break;
        }
    }

    public void ResolveEndOfTurnStatuses()
    {
        if (_activeStatuses.TryGetValue(StatusType.Poison, out int poisonStacks) && poisonStacks > 0)
        {
            ApplyEffect(EffectType.LoseHp, poisonStacks);
            _activeStatuses[StatusType.Poison] -= 1;
            if (_activeStatuses[StatusType.Poison] <= 0) _activeStatuses.Remove(StatusType.Poison);
        }

        var turnBasedStatuses = new[] { StatusType.Weak, StatusType.Vulnerable };
        foreach (var status in turnBasedStatuses)
        {
            if (_activeStatuses.TryGetValue(status, out int stacks) && stacks > 0)
            {
                _activeStatuses[status] -= 1;
                if (_activeStatuses[status] <= 0) _activeStatuses.Remove(status);
            }
        }
    }

    public bool IsDefeated => CurrentProgress == 0;
}