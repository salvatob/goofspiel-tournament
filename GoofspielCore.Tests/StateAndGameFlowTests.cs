using GoofspielCore.Players;
using Xunit;

namespace GoofspielCore.Tests;

public sealed class StateAndGameFlowTests {
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(15)]
    public void FullCreatesOneBasedHandsAndDeck(int count) {
        var state = State.Full(count);
        var expected = Enumerable.Range(1, count).Select(i => (byte)i).ToArray();

        Assert.Equal(expected, state.HandA.Select(card => card.Value));
        Assert.Equal(expected, state.HandB.Select(card => card.Value));
        Assert.Equal(expected, state.Deck.Select(card => card.Value));
        Assert.Equal(count == 0, state.IsTerminal);
    }

    [Fact]
    public void RemoveAfterPlayingRemovesBothBidsButNotThePrize() {
        var state = State.Full(3);
        var next = state.RemoveAfterPlaying(new SimultaneousMove(1, 3));

        Assert.False(next.HandA.Contains(1));
        Assert.False(next.HandB.Contains(3));
        Assert.True(next.HandA.Contains(3));
        Assert.True(next.HandB.Contains(1));
        Assert.Equal(state.Deck, next.Deck);
        Assert.True(state.HandA.Contains(1));
        Assert.True(state.HandB.Contains(3));
    }

    [Fact]
    public void StateHasValueEquality() {
        var state = State.Full(3);
        Assert.Equal(state, State.Full(3));
        Assert.Equal(state.GetHashCode(), State.Full(3).GetHashCode());
        Assert.NotEqual(state, state with { Deck = state.Deck.Remove(1) });
    }

    [Fact]
    public async Task PlaysAllRoundsAndReturnsTheScoreDifference() {
        var playerA = new ScriptedPlayer(3, 1, 2);
        var playerB = new ScriptedPlayer(1, 3, 2);
        var deck = new PredefinedDeckManager(new Card[] { 2, 3, 1 });
        var manager = new GameManager(playerA, playerB, deck, State.Full(3));
        using var cts = new CancellationTokenSource();

        var score = await manager.PlayAsync(cts.Token);

        Assert.Equal(-1, score);
        Assert.Equal(new byte[] { 2, 3, 1 }, playerA.Prizes);
        Assert.Equal(playerA.Prizes, playerB.Prizes);
        Assert.Equal(3, playerA.States.Count);
        Assert.Equal(playerA.States, playerB.States);
        Assert.All(playerA.Tokens, token => Assert.Equal(cts.Token, token));
        Assert.All(playerB.Tokens, token => Assert.Equal(cts.Token, token));
        Assert.Equal(new byte[] { 1, 3 }, playerA.States[0].Deck.Select(card => card.Value));
        Assert.False(playerA.States[1].HandA.Contains(3));
        Assert.False(playerA.States[1].HandB.Contains(1));
        Assert.False(playerA.States[2].HandA.Contains(1));
        Assert.False(playerA.States[2].HandB.Contains(3));
        Assert.True(playerA.States[2].IsTerminal);
    }

    [Fact]
    public async Task EmptyGameDoesNotAskForMovesOrDrawPrizes() {
        var playerA = new ScriptedPlayer();
        var playerB = new ScriptedPlayer();
        var manager = new GameManager(playerA, playerB, new PredefinedDeckManager(Array.Empty<Card>()), State.Full(0));

        Assert.Equal(0, await manager.PlayAsync(CancellationToken.None));
        Assert.Empty(playerA.States);
        Assert.Empty(playerB.States);
    }

    [Fact]
    public async Task GameCanFinishWithPositiveScoreDifference() {
        var playerA = new ScriptedPlayer(1, 2);
        var playerB = new ScriptedPlayer(2, 1);
        var deck = new PredefinedDeckManager(new Card[] { 1, 2 });
        var manager = new GameManager(playerA, playerB, deck, State.Full(2));

        Assert.Equal(1, await manager.PlayAsync(CancellationToken.None));
    }

    private sealed class ScriptedPlayer(params int[] bids) : IPlayer {
        private readonly Queue<int> _bids = new(bids);
        public List<State> States { get; } = new();
        public List<byte> Prizes { get; } = new();
        public List<CancellationToken> Tokens { get; } = new();

        public ValueTask<SingleMove> ChooseMoveAsync(State state, byte currentPrize, CancellationToken cancellationToken) {
            States.Add(state);
            Prizes.Add(currentPrize);
            Tokens.Add(cancellationToken);
            return ValueTask.FromResult(new SingleMove(_bids.Dequeue()));
        }
    }
}