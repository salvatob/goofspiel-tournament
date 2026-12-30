namespace GoofspielCore;

public struct MoveGenerator {
    public List<SimultaneousMove> GenerateMoves(State state, byte currentPot) {
        var moves = new List<SimultaneousMove>(state.HandA.Count * state.HandB.Count);
        foreach (var cardA in state.HandA) {
            foreach (var cardB in state.HandB) {
                moves.Add(new SimultaneousMove(cardA, cardB));
            }
        }

        return moves;
    }

    public static long Perft(State s, int depth) {
        if (depth < 0) {
            throw new ArgumentOutOfRangeException(nameof(depth));
        }

        if (depth == 0) {
            return 1;
        }

        if (depth > s.HandA.Count || depth > s.HandB.Count || depth > s.Deck.Count) {
            return 0;
        }

        return CountNodes(new MoveGenerator(), s, depth);
    }

    private static long CountNodes(MoveGenerator moveGenerator, State state, int depth) {
        if (depth == 0) {
            return 1;
        }

        long nodes = 0;
        var prize = state.Deck.HighestCard;
        var stateAfterPrize = state with { Deck = state.Deck.Remove(prize) };

        foreach (var move in moveGenerator.GenerateMoves(stateAfterPrize, prize)) {
            nodes = checked(nodes + CountNodes(moveGenerator, stateAfterPrize.RemoveAfterPlaying(move), depth - 1));
        }

        return nodes;
    }
}