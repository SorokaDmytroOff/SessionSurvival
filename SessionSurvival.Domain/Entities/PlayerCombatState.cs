using SessionSurvival.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SessionSurvival.Domain.Entities;

public sealed class PlayerCombatState
{
    public Student Player { get; private set; }

    private readonly List<CombatCard> _drawPile = new();
    private readonly List<CombatCard> _hand = new();
    private readonly List<CombatCard> _discardPile = new();
    private readonly List<CombatCard> _exhaustPile = new();

    public IReadOnlyList<CombatCard> DrawPile => _drawPile.AsReadOnly();
    public IReadOnlyList<CombatCard> Hand => _hand.AsReadOnly();
    public IReadOnlyList<CombatCard> DiscardPile => _discardPile.AsReadOnly();
    public IReadOnlyList<CombatCard> ExhaustPile => _exhaustPile.AsReadOnly();

    private PlayerCombatState(Student player, IEnumerable<Card> deckTemplate)
    {
        Player = player;
        _drawPile.AddRange(deckTemplate.Select(CombatCard.Create));
        ShuffleDrawPile();
    }

    public static PlayerCombatState Create(Student player, IEnumerable<Card> deckTemplate)
    {
        if (player == null) throw new ArgumentNullException(nameof(player));
        if (deckTemplate == null || !deckTemplate.Any()) throw new ArgumentException("Deck cannot be empty.");

        return new PlayerCombatState(player, deckTemplate);
    }

    public void ShuffleDrawPile()
    {
        var rng = new Random();
        var shuffled = _drawPile.OrderBy(_ => rng.Next()).ToList();
        _drawPile.Clear();
        _drawPile.AddRange(shuffled);
    }

    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (!_drawPile.Any())
            {
                if (!_discardPile.Any()) break;
                _drawPile.AddRange(_discardPile);
                _discardPile.Clear();
                ShuffleDrawPile();
            }

            var card = _drawPile.First();
            _drawPile.RemoveAt(0);
            _hand.Add(card);
        }
    }

    public void MovePlayedCardToDiscard(Guid combatCardId)
    {
        var card = _hand.FirstOrDefault(c => c.Id == combatCardId);
        if (card != null)
        {
            _hand.Remove(card);
            _discardPile.Add(card);
        }
    }

    public void EndTurn()
    {
        _discardPile.AddRange(_hand);
        _hand.Clear();
        Player.ApplyEffect(EffectType.GainArmor, -Player.Armor);
    }
}