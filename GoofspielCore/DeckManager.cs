using System.Diagnostics;
using System.Numerics;

namespace GoofspielCore;

public class DeckManager {
    private readonly Random _random;

    public DeckManager(int seed = 69) : this(new Random(seed)){ }

    public DeckManager(Random random) {
        _random = random;
    }

    public Card DrawNextPrize(ref State state) {
        if (state.IsTerminal) {
            throw new InvalidOperationException("There are no prizes left to draw.");
        }
        
        // TODO fix this
        var selectedIndex = _random.Next(state.Deck.Count-1) + 1;
        var prizeCard = state.Deck.GetEnumerator().Take(5);
        // state = default(State);
        
        throw new InvalidOperationException("The prize deck is inconsistent.");
    }
}
