using Xunit;

namespace GoofspielCore.Tests;

public sealed class DeckManagerTests {
    [Fact]
    public void PredefinedDeckDrawsInOrderAndRemovesPrizes() {
        var deck = new PredefinedDeckManager(new Card[] { 3, 1, 2 });
        var state = State.Full(3);
        var original = state;

        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        Assert.False(state.Deck.Contains(3));
        Assert.Equal(new Card(1), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        Assert.True(state.IsTerminal);
        Assert.Equal(original.HandA, state.HandA);
        Assert.Equal(original.HandB, state.HandB);
        Assert.Throws<InvalidOperationException>(() => deck.DrawNextPrize(ref state));
    }

    [Fact]
    public void PredefinedDeckRejectsMissingPrizeWithoutConsumingIt() {
        var deck = new PredefinedDeckManager(new Card[] { 2 });
        var state = State.Full(1);
        var original = state;

        Assert.Throws<InvalidOperationException>(() => deck.DrawNextPrize(ref state));
        Assert.Equal(original, state);
        state = State.Full(2);
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 3)]
    public void RandomDeckCanDrawEitherEndOfTheDeck(bool chooseLast, int expected) {
        var deck = new RandomDeckManager(new EdgeRandom(chooseLast));
        var state = State.Full(3);
        var original = state;

        Assert.Equal(new Card((byte)expected), deck.DrawNextPrize(ref state));
        Assert.False(state.Deck.Contains(expected));
        Assert.Equal(2, state.Deck.Count);
        Assert.Equal(original.HandA, state.HandA);
        Assert.Equal(original.HandB, state.HandB);
    }

    [Fact]
    public void RandomDeckDrawsEveryPrizeExactlyOnceAndRejectsEmptyDeck() {
        var deck = new RandomDeckManager(42);
        var state = State.Full(5);
        var drawn = new List<byte>();
        while (!state.IsTerminal) {
            drawn.Add(deck.DrawNextPrize(ref state).Value);
        }

        Assert.Equal(new byte[] { 1, 2, 3, 4, 5 }, drawn.OrderBy(card => card));
        Assert.Throws<InvalidOperationException>(() => deck.DrawNextPrize(ref state));
    }

    [Fact]
    public void RandomDeckUndrawRestoresTheLastCardToTheTop() {
        var deck = new RandomDeckManager(new EdgeRandom(true));
        var state = State.Full(3);

        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        deck.UndrawCard(new Card(2), ref state);

        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(1), deck.DrawNextPrize(ref state));
    }

    [Fact]
    public void RandomDeckUndrawsMultipleCardsInReverseDrawOrder() {
        var deck = new RandomDeckManager(new EdgeRandom(true));
        var state = State.Full(3);

        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(1), deck.DrawNextPrize(ref state));
        deck.UndrawCard(new Card(1), ref state);
        deck.UndrawCard(new Card(2), ref state);
        deck.UndrawCard(new Card(3), ref state);

        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(1), deck.DrawNextPrize(ref state));
    }

    [Fact]
    public void RandomDeckRejectsInvalidUndrawWithoutChangingStateOrHistory() {
        var deck = new RandomDeckManager(new EdgeRandom(true));
        var state = State.Full(3);
        var original = state;

        Assert.Throws<InvalidOperationException>(() => deck.UndrawCard(new Card(3), ref state));
        Assert.Equal(original, state);

        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
        var afterDraws = state;
        Assert.Throws<InvalidOperationException>(() => deck.UndrawCard(new Card(3), ref state));
        Assert.Equal(afterDraws, state);

        deck.UndrawCard(new Card(2), ref state);
        Assert.Equal(new Card(2), deck.DrawNextPrize(ref state));
    }

    [Fact]
    public void RandomDeckRejectsReturningCardAlreadyInStateWithoutChangingHistory() {
        var deck = new RandomDeckManager(new EdgeRandom(true));
        var state = State.Full(3);
        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
        state = state with { Deck = state.Deck.Add(3) };
        var original = state;

        Assert.Throws<InvalidOperationException>(() => deck.UndrawCard(new Card(3), ref state));
        Assert.Equal(original, state);

        state = state with { Deck = state.Deck.Remove(3) };
        deck.UndrawCard(new Card(3), ref state);
        Assert.Equal(new Card(3), deck.DrawNextPrize(ref state));
    }

    private sealed class EdgeRandom(bool chooseLast) : Random {
        public override int Next(int maxValue) => chooseLast ? maxValue - 1 : 0;
    }
}