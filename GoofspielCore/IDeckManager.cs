namespace GoofspielCore;

public interface IDeckManager {
    
    /// <summary>
    /// Draws the next prize card and removes it from the State deck.
    /// </summary>
    /// <param name="state">The state from which the card is drawn and removed.</param>
    /// <returns>The chosen prize card.</returns>
    /// <exception cref="InvalidOperationException">Thrown if there are no more prizes left to draw.</exception>
    public Card DrawNextPrize(ref State state);
}