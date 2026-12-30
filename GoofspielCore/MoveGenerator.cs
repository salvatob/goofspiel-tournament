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

    public long Perft(State s, int depth) {
        if (depth < 0) {
            throw new ArgumentOutOfRangeException(nameof(depth));
        }

        if (depth == 0) {
            return 1;
        }

        if (depth > s.HandA.Count || depth > s.HandB.Count || depth > s.Deck.Count) {
            return 0;
        }

        long nodes = 1;
        for (var round = 0; round < depth; round++) {
            nodes = checked(nodes * (s.HandA.Count - round));
            nodes = checked(nodes * (s.HandB.Count - round));
            nodes = checked(nodes * (s.Deck.Count - round));
        }

        return nodes;
    }
}