using System.Collections;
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
    
    public bool IsTerminal =>  Deck.IsEmpty;
    
    
    public override int GetHashCode() => HashCode.Combine(HandA, HandB, Deck);
    
    
    
    public readonly record struct CardSet : IEnumerable<Card>{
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


        public bool IsEmpty => _cards == 0;

        public int Count => BitOperations.PopCount((uint)_cards);

        public byte LowestCard => IsEmpty ? (byte)0 : (byte)BitOperations.TrailingZeroCount((uint)_cards);

        public byte HighestCard => IsEmpty ? (byte)0 : (byte)(31 - BitOperations.LeadingZeroCount((uint)_cards));

        public IEnumerator GetEnumerator() => new Enumerator(_cards);
        IEnumerator<Card> IEnumerable<Card>.GetEnumerator() => new Enumerator(_cards);
        
        // TODO check this enumerator
        public struct Enumerator : IEnumerator<Card> {
            private ushort _remaining;
            internal Enumerator(ushort cards) {
                _remaining = cards;
                Current = default;
            }

            public Card Current { get; private set; }
            object IEnumerator.Current => Current;

            public bool MoveNext() {
                if (_remaining == 0) {
                    return false;
                }

                Current = new Card((byte)BitOperations.TrailingZeroCount((uint)_remaining));
                _remaining &= (ushort)(_remaining - 1);
                return true;
            }

            public void Reset() {
                throw new NotImplementedException();
            }
            
            public void Dispose() {}
        }
    }
}
