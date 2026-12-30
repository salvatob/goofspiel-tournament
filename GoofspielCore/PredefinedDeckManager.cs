namespace GoofspielCore;

public struct PredefinedDeckManager : IDeckManager {
    // could use a queue, but it is better to keep the cards for backtracking moves
    private readonly List<Card> _deck;
    private int _drawnPrizes = 0;

    public PredefinedDeckManager(IEnumerable<Card> cards) {
        _deck = new List<Card>(cards);
    }
    
    ///<inheritdoc/>
    public Card DrawNextPrize(ref State state) {
        if (_drawnPrizes >= _deck.Count) throw new InvalidOperationException("The deck has no more cards to draw.");
        
        var prize = _deck[_drawnPrizes];
        
        if (!state.Deck.Contains(prize)) throw new InvalidOperationException("The state deck does not contain the predefined prize card.");

        _drawnPrizes++;
        state = state with {Deck = state.Deck.Remove(prize)};
        return prize;
    }

    
    ///<inheritdoc/>
    public void UndrawCard(Card card, ref State state) {
        var expected = _deck[--_drawnPrizes];
        if (card != expected) throw new InvalidOperationException("The card to be undrawn is not the last card drawn.");
        
        
        state = state with {Deck = state.Deck.Add(card)};
        
    }
}
