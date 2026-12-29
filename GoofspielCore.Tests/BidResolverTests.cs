using Xunit;

namespace GoofspielCore.Tests;

public sealed class BidResolverTests {
    [Theory]
    [InlineData(3, 1, 7, 7)]
    [InlineData(1, 3, 7, -7)]
    [InlineData(2, 2, 7, 0)]
    [InlineData(3, 1, 0, 0)]
    public void ResolvesBidAndDiscardsBothCards(int bidA, int bidB, ushort pot, int expected) {
        var state = State.Full(3);
        var original = state;
        var score = new BidResolver().Resolve(ref state, new SimultaneousMove(bidA, bidB), pot);

        Assert.Equal(expected, score);
        Assert.False(state.HandA.Contains(bidA));
        Assert.False(state.HandB.Contains(bidB));
        Assert.Equal(2, state.HandA.Count);
        Assert.Equal(2, state.HandB.Count);
        Assert.Equal(original.Deck, state.Deck);
    }
}