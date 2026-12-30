using System.Diagnostics;
using System.Numerics;

namespace GoofspielCore;

public struct RandomDeckManager  : IDeckManager{
    private readonly Random _random;

    public RandomDeckManager(int seed = 69) : this(new Random(seed)){ }

    public RandomDeckManager(Random random) {
        _random = random;
    }

    ///<inheritdoc/>
    public Card DrawNextPrize(ref State state) {
        if (state.IsTerminal) {
            throw new InvalidOperationException("There are no prizes left to draw.");
        }
        
        // TODO test this
        var selectedIndex = _random.Next(state.Deck.Count);
        
        Card prizeCard = state.Deck.ElementAt(selectedIndex);
        
        state = state with {Deck = state.Deck.Remove(prizeCard)};
        
        return prizeCard;        
    }

    public void UndrawCard(Card card, ref State state) {
        if (state.Deck.Contains(card)) {
            throw new InvalidOperationException("State deck already contains the card to be undrawn.");
        }

        state = state with {Deck = state.Deck.Add(card)};
    }
}
