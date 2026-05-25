using System;
using System.Collections.Generic;
using SessionSurvival.Domain.Enums;
using SessionSurvival.Domain.Interfaces;

namespace SessionSurvival.Domain.Entities;

public sealed class Student : ITargetable
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Role { get; private set; }

    public int SleepHp { get; private set; }
    public int TimeMana { get; private set; }
    public int Armor { get; private set; }

    private readonly Dictionary<StatusType, int> _activeStatuses = new();
    public IReadOnlyDictionary<StatusType, int> ActiveStatuses => _activeStatuses;

    private Student()
    {
        Name = null!;
        Role = null!;
    }

    private Student(Guid id, string name, string role, int sleepHp, int timeMana)
    {
        Id = id;
        Name = name;
        Role = role;
        SleepHp = sleepHp;
        TimeMana = timeMana;
        Armor = 0;
    }

    public static Student Create(string name, string role, int sleepHp, int timeMana)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required.");
        return new Student(Guid.NewGuid(), name, role, sleepHp, timeMana);
    }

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
                    SleepHp -= remainingDamage;
                }
                if (SleepHp < 0) SleepHp = 0;
                break;

            case EffectType.LoseHp:
                SleepHp -= value;
                if (SleepHp < 0) SleepHp = 0;
                break;

            case EffectType.Heal:
                SleepHp += value;
                break;

            case EffectType.GainMana:
                TimeMana += value;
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
}