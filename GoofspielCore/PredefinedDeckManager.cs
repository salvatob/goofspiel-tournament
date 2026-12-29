namespace GoofspielCore;

public class PredefinedDeckManager : IDeckManager {
    private readonly Queue<Card> _deck;


    public PredefinedDeckManager(IEnumerable<Card> cards) {
        _deck = new Queue<Card>(cards);
    }
    
    ///<inheritdoc/>
    public Card DrawNextPrize(ref State state) {
        if (_deck.Count == 0) throw new InvalidOperationException("The deck is empty.");
        if (!state.Deck.Contains(_deck.Peek())) throw new InvalidOperationException("The state deck does not contain the predefined prize card.");
        
        var prize = _deck.Dequeue();
        
        state = state with {Deck = state.Deck.Remove(prize)};
        return prize;
    }
}
