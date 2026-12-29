using System.Diagnostics;
using System.Numerics;

namespace GoofspielCore;

public class RandomDeckManager  : IDeckManager{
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
        var selectedIndex = _random.Next(state.Deck.Count-1) + 1;
        
        Card prizeCard = state.Deck.ElementAt(selectedIndex);
        
        state = state with {Deck = state.Deck.Remove(prizeCard)};
        
        return prizeCard;        
    }
}
