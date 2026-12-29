using System.Collections;
using Xunit;

namespace GoofspielCore.Tests;

public sealed class CardAndStateTests {
    [Fact]
    public void CardSupportsValueEqualityComparisonAndConversion() {
        Card card = 5;
        Assert.Equal(new Card(5), card);
        Assert.NotEqual(new Card(4), card);
        Assert.True(card == 5);
        Assert.True(card != 4);
        Assert.True(card > 4);
        Assert.True(card >= 5);
        Assert.True(card < 6);
        Assert.True(card <= 5);
    }

    [Fact]
    public void SimultaneousMoveAcceptsSingleMoves() {
        var move = new SimultaneousMove(new SingleMove(2), new SingleMove(3));
        Assert.Equal(new Card(2), move.CardA);
        Assert.Equal(new Card(3), move.CardB);
        Assert.Equal(new SimultaneousMove(2, 3), move);
    }

    [Fact]
    public void CardSetMapsFirstAndLastBitsToOneBasedRanks() {
        var cards = new State.CardSet((ushort)0x8001);
        Assert.Equal(new byte[] { 1, 16 }, cards.Select(card => card.Value));
        Assert.Equal(2, cards.Count);
        Assert.Equal((byte)1, cards.LowestCard);
        Assert.Equal((byte)16, cards.HighestCard);
        Assert.Equal(cards, default(State.CardSet).Add(1).Add(16));
        Assert.True(cards.Contains(16));
        Assert.False(cards.Remove(16).Contains(16));
    }

    [Fact]
    public void CardSetAddRemoveAndContainsPreserveOriginal() {
        var original = default(State.CardSet);
        var cards = original.Add(1).Add(7).Add(15).Add(7);
        var remaining = cards.Remove(7).Remove(3);

        Assert.True(original.IsEmpty);
        Assert.Equal(3, cards.Count);
        Assert.True(cards.Contains(7));
        Assert.False(remaining.Contains(7));
        Assert.Equal(new byte[] { 1, 15 }, remaining.Select(card => card.Value));
        Assert.Equal(new State.CardSet((ushort)0x4001), remaining);
    }

    [Fact]
    public void EmptyCardSetHasNoCards() {
        var cards = default(State.CardSet);
        Assert.True(cards.IsEmpty);
        Assert.Equal(0, cards.Count);
        Assert.Equal((byte)0, cards.LowestCard);
        Assert.Equal((byte)0, cards.HighestCard);
        Assert.Empty(cards);
    }

    [Fact]
    public void CardSetCanBeEnumeratedThroughBothInterfaces() {
        var cards = new State.CardSet((ushort)0x0011);
        Assert.Equal(new byte[] { 1, 5 }, ((IEnumerable<Card>)cards).Select(card => card.Value));
        Assert.Equal(new byte[] { 1, 5 }, ((IEnumerable)cards).Cast<Card>().Select(card => card.Value));
    }
}