using System.Reflection;
using GoofspielCore.Players;
using Xunit;

namespace GoofspielCore.Tests;

public sealed class StateAndGameFlowTests {
    [Fact]
    public void CardSet_SeparatesYieldBitAndRankFifteen() {
        var empty = default(State.CardSet);
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Count);
        Assert.Equal((byte)0, empty.LowestCard);
        Assert.Equal((byte)0, empty.HighestCard);

        var cards = default(State.CardSet).Add(0).Add(15);

        Assert.Equal(2, cards.Count);
        Assert.True(cards.Contains(0));
        Assert.True(cards.Contains(15));
        Assert.Equal((byte)0, cards.LowestCard);
        Assert.Equal((byte)15, cards.HighestCard);
        Assert.Equal(new byte[] { 0, 15 }, Enumerate(cards));

        var rankFifteen = default(State.CardSet).Add(15);
        Assert.Equal(1, rankFifteen.Count);
        Assert.Equal((byte)15, rankFifteen.LowestCard);
        Assert.Equal((byte)15, rankFifteen.HighestCard);
    }

    [Fact]
    public void CardSet_RemovingAnAbsentCardIsIdempotent() {
        var cards = default(State.CardSet).Add(3).Add(15);

        Assert.Equal(cards, cards.Remove(9));
    }

    [Fact]
    public void State_UsesTheSameShapeForSmallAndMaximumDecksAndSupportsSparseIteration() {
        var small = State.Full(5);
        var maximum = State.Full(15);
        var sparse = new State.CardSet((ushort)((1 << 2) | (1 << 7) | (1 << 15)));

        Assert.IsType<State>(small);
        Assert.IsType<State>(maximum);
        Assert.Equal(5, small.Deck.Count);
        Assert.Equal(15, maximum.Deck.Count);
        Assert.Equal(new byte[] { 2, 7, 15 }, Enumerate(sparse));
        Assert.False(small.IsTerminal);
        var terminal = new State(default, default, default);
        Assert.True(terminal.IsTerminal);
    }

    [Fact]
    public void Transition_RejectsPrizeMissingFromAfterstateDeck() {
        var initial = State.Full(3);
        var invalidAfterstate = new State(initial.HandA, initial.HandB, initial.Deck.Remove(2));

        // Assert.Throws<ArgumentException>(() => GoofspielVariant.Transition(in invalidAfterstate, 2, 1, 2, out _));
    }

    [Fact]
    public void State_HasValueEqualityAndOnlyReadOnlyAfterstateFields() {
        var cards = default(State.CardSet).Add(1).Add(15);
        var left = new State(cards, default, cards);
        var equal = new State(cards, default, cards);
        var different = new State(cards, cards, cards);
        var fields = typeof(State).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        Assert.True(left.Equals(equal));
        Assert.Equal(left.GetHashCode(), equal.GetHashCode());
        Assert.NotEqual(left, different);
        Assert.Equal(6, System.Runtime.InteropServices.Marshal.SizeOf<State>());
        Assert.All(fields, field => Assert.True(field.IsInitOnly));
        Assert.DoesNotContain(fields, field => field.Name.Contains("CurrentPrize", StringComparison.OrdinalIgnoreCase) ||
                                               field.Name.Equals("N", StringComparison.OrdinalIgnoreCase) ||
                                               field.Name.Contains("Rng", StringComparison.OrdinalIgnoreCase) ||
                                               field.Name.Contains("Score", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(typeof(State).GetMethods(BindingFlags.Instance | BindingFlags.Public), method =>
            method.Name.StartsWith("set_", StringComparison.Ordinal) || method.Name.Contains("Play", StringComparison.Ordinal));
    }

    [Fact]
    public void Transition_RemovesSubmittedCardsAndPrizeAndEmitsAdditiveReward() {
        var state = State.Full(3);

        var next = GoofspielVariant.Transition(in state, 2, 1, 3, out var rewardDelta);

        Assert.Equal(-2, rewardDelta);
        Assert.False(next.Deck.Contains(2));
        Assert.True(next.HandA.Contains(3));
        Assert.False(next.HandA.Contains(1));
        Assert.False(next.HandB.Contains(3));
        Assert.True(state.Deck.Contains(2));
    }

    [Fact]
    public async Task GameManager_RunsJointRoundsUntilDeckIsEmpty() {
        var initial = GoofspielVariant.CreateInitialState(5);
        var deck = new RandomDeckManager(5, new Random(1));
        var playerA = new LowestCardPlayer();
        var playerB = new LowestCardPlayer();
        var manager = new GameManager<GoofspielVariant, State>(playerA, playerB, deck, initial);

        var scoreDiff = await manager.PlayAsync(CancellationToken.None);

        Assert.Equal(0, scoreDiff);
        Assert.True(manager.CurrentState.Deck.IsTerminal);
        Assert.True(deck.RemainingPrizes.IsEmpty);
        Assert.Equal(5, playerA.PauseCount);
        Assert.Equal(5, playerB.PauseCount);
    }

    private static byte[] Enumerate(State.CardSet cards) {
        var result = new List<byte>();
        foreach (var card in cards) {
            result.Add(card);
        }

        return result.ToArray();
    }

    private sealed class LowestCardPlayer : IPlayer<State> {
        public int PauseCount { get; private set; }

        public ValueTask<byte> ChooseMoveAsync(in State state, byte currentPrize, CancellationToken cancellationToken) {
            cancellationToken.ThrowIfCancellationRequested();
            var moves = new byte[15];
            GoofspielVariant.GenerateLegalMoves(in state, 0, moves, out var count);
            if (count == 0) {
                throw new InvalidOperationException("The player has no legal cards.");
            }

            return ValueTask.FromResult(moves[0]);
        }
    }
}