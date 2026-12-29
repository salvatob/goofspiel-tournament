using System.Collections;
using System.Diagnostics;
using System.Numerics;

namespace GoofspielCore;

public readonly record struct State {
    public readonly CardSet HandA { get; init; }
    public readonly CardSet HandB { get; init; }
    public readonly CardSet Deck { get; init; }

    public State(CardSet handA, CardSet handB, CardSet deck) {
        HandA = handA;
        HandB = handB;
        Deck = deck;
    }

    public static State Full(int cardCount) {
        var fullSet = new CardSet(cardCount);
        return new State(fullSet,fullSet,fullSet);
    }


    public bool IsTerminal => Deck.IsEmpty;


    public override int GetHashCode() => HashCode.Combine(HandA, HandB, Deck);

    public State RemoveAfterPlaying(SimultaneousMove move) {
        return new State(
            HandA.Remove(move.CardA),
            HandB.Remove(move.CardB),
            Deck
        );
    }

    public readonly record struct CardSet : IEnumerable<Card> {
        private readonly ushort _cards;

        public CardSet(ushort cardMask) => _cards = cardMask;
        public CardSet(int cardCount) => _cards = (ushort)((ushort)(1 << cardCount) - 1);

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

        public Enumerator GetEnumerator() => new Enumerator(_cards);
        IEnumerator<Card> IEnumerable<Card>.GetEnumerator() => GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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

            public void Reset() { }

            public void Dispose() { }
        }
    }
}