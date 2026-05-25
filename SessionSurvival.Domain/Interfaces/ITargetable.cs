using System;
using System.Collections.Generic;
using SessionSurvival.Domain.Enums;

namespace SessionSurvival.Domain.Interfaces;

public interface ITargetable
{
    Guid Id { get; }
    IReadOnlyDictionary<StatusType, int> ActiveStatuses { get; }

    void ApplyEffect(EffectType effectType, int value);
    void ApplyStatus(StatusType status, int value);
    void ResolveEndOfTurnStatuses();
}