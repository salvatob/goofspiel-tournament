namespace GoofspielCore;

public interface IDeckManager {
    
    /// <summary>
    /// Draws the next prize card and removes it from the State deck.
    /// </summary>
    /// <param name="state">The state from which the card is drawn and removed.</param>
    /// <returns>The chosen prize card.</returns>
    /// <exception cref="InvalidOperationException">Thrown if there are no more prizes left to draw.</exception>
    public Card DrawNextPrize(ref State state);


    /// <summary>
    /// Puts the card back into the deck.
    /// </summary>
    /// <param name="card">Card that should be put on the top of the prize deck.</param>
    /// <param name="state">State to which to return the card.</param>
    /// <exception cref="InvalidOperationException">Thrown if the card is not in the last card drawn from the deck.</exception>
    public void UndrawCard(Card card, ref State state);
}