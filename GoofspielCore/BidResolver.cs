namespace GoofspielCore;

public struct BidResolver {
    /// <summary>
    /// Determines which player won the current pot and mutates the state accordingly.
    /// </summary>
    /// <param name="state"></param>
    /// <param name="move">The bids of both the players.</param>
    /// <param name="pot">Value of the prize cards currently bid for.</param>
    /// <returns>The score difference reached this round.</returns>
    public int Resolve(ref State state, SimultaneousMove move, ushort pot) {
        state = state.RemoveAfterPlaying(move);

        return (move.CardA.Value - move.CardB.Value) switch {
            0 => 0, // tie
            > 0 => pot, // player A won
            < 0 => -pot // player B won
        };
    }
}
