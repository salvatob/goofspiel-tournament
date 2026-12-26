namespace GoofspielCore;

public struct State {
    public CardSet HandA { get; set; }
    public CardSet HandB { get; set; }
    public CardSet Deck { get; set; }
    public int Score { get; set; }


    public void PlayMove(SimultaneousMove move) {
        HandA.RemoveCard(move.CardA.Card);
        HandB.RemoveCard(move.CardB.Card);
    } 
    
    public struct CardSet {
        public short Cards { get; set; }

        public void AddCard(byte val) {
            Cards |= (short) (1 << (val - 1));
        }
        
        public bool HasCard(byte val) {
            return (Cards & (1 << (val - 1))) != 0;
        }

        public void RemoveCard(byte val) {
            Cards ^= (short) (1 << (val - 1));
        }
    }
}

public record struct SideMove {
    public byte Card;
}

public record struct SimultaneousMove {
    public SideMove CardA;
    public SideMove CardB;
}
