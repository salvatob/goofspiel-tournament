using System.Diagnostics;
using System.Numerics;

namespace GoofspielCore;

public readonly record struct State {
    public readonly CardSet HandA;
    public readonly CardSet HandB;
    public readonly CardSet Deck;
    
    public State(CardSet handA, CardSet handB, CardSet deck) {
        HandA = handA;
        HandB = handB;
        Deck = deck;
    }
    
    public override int GetHashCode() => HashCode.Combine(HandA, HandB, Deck);
    
    public readonly record struct CardSet {
        private readonly ushort _cards;

        public CardSet(ushort cards) => _cards = cards;

        public CardSet Add(Card card) {
            // TODO probably remove thses checks
            Debug.Assert(card <= 15, "CardSet supports values from 0 through 15.");
            return new CardSet((ushort)(_cards | (1 << card.Value)));
        }
        
        public CardSet Remove(Card card) {
            Debug.Assert(card <= 15, "CardSet supports values from 0 through 15.");
            return new CardSet((ushort)(_cards & (ushort)~(1 << card.Value)));
        }


        public bool Contains(Card card) {
            Debug.Assert(card <= 15, "CardSet supports values from 0 through 15.");
            return (_cards & (1 << card.Value)) != 0;
        }


        public bool IsTerminal => _cards == 0;

        public int Count => BitOperations.PopCount((uint)_cards);

        public byte LowestCard => IsTerminal ? (byte)0 : (byte)BitOperations.TrailingZeroCount((uint)_cards);

        public byte HighestCard => IsTerminal ? (byte)0 : (byte)(31 - BitOperations.LeadingZeroCount((uint)_cards));

        // public Enumerator GetEnumerator() => new(_cards);
        
        // TODO check this enumerator
        public struct Enumerator {
            private ushort _remaining;
            internal Enumerator(ushort cards) {
                _remaining = cards;
                Current = 0;
            }

            public byte Current { get; private set; }

            public bool MoveNext() {
                if (_remaining == 0) {
                    return false;
                }

                Current = (byte)BitOperations.TrailingZeroCount((uint)_remaining);
                _remaining &= (ushort)(_remaining - 1);
                return true;
            }
        }
    }
}
