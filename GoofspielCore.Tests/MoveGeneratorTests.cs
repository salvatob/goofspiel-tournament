using Xunit;

namespace GoofspielCore.Tests;

public sealed class MoveGeneratorTests {
    [Fact]
    public void GeneratesEveryPairFromUnequalHandsIncludingTiesAndHighCards() {
        var state = new State(
            default(State.CardSet).Add(2).Add(16),
            default(State.CardSet).Add(1).Add(2).Add(16),
            default
        );

        var moves = new MoveGenerator().GenerateMoves(state, 7);

        Assert.Equal(new[] {
            new SimultaneousMove(2, 1),
            new SimultaneousMove(2, 2),
            new SimultaneousMove(2, 16),
            new SimultaneousMove(16, 1),
            new SimultaneousMove(16, 2),
            new SimultaneousMove(16, 16)
        }, moves);
    }

    [Fact]
    public void ReturnsNoMovesWhenEitherHandIsEmpty() {
        var generator = new MoveGenerator();
        var cards = default(State.CardSet).Add(1);

        Assert.Empty(generator.GenerateMoves(new State(default, cards, default), 1));
        Assert.Empty(generator.GenerateMoves(new State(cards, default, default), 1));
    }

    [Fact]
    public void GeneratesAllPairsForFullSixteenCardHands() {
        var moves = new MoveGenerator().GenerateMoves(State.Full(16), 16);

        Assert.Equal(256, moves.Count);
        Assert.Equal(256, moves.Distinct().Count());
        Assert.Contains(new SimultaneousMove(16, 16), moves);
        Assert.Equal(Enumerable.Range(1, 16).Select(value => (byte)value), moves.Select(move => move.CardA.Value).Distinct().Order());
        Assert.Equal(Enumerable.Range(1, 16).Select(value => (byte)value), moves.Select(move => move.CardB.Value).Distinct().Order());
    }

    [Fact]
    public void PotAndEmptyDeckDoNotChangeLegalMoves() {
        var state = new State(
            default(State.CardSet).Add(3).Add(8),
            default(State.CardSet).Add(5).Add(8),
            default
        );
        var generator = new MoveGenerator();

        Assert.Equal(generator.GenerateMoves(state, 0), generator.GenerateMoves(state, byte.MaxValue));
        Assert.Equal(4, generator.GenerateMoves(state, 0).Count);
    }

    [Fact]
    public void PerftCountsFullGameTreePathsAtEachDepth() {
        var state = State.Full(2);

        Assert.Equal(1, MoveGenerator.Perft(state, 0));
        Assert.Equal(8, MoveGenerator.Perft(state, 1));
        Assert.Equal(8, MoveGenerator.Perft(state, 2));
        Assert.Equal(0, MoveGenerator.Perft(state, 3));
    }

    [Fact]
    public void PerftCountsUnequalHandsAndDeckAndLeavesStateUnchanged() {
        var state = new State(
            default(State.CardSet).Add(1).Add(3).Add(5),
            default(State.CardSet).Add(2).Add(4),
            default(State.CardSet).Add(1).Add(2).Add(3)
        );
        var original = state;

        Assert.Equal(18, MoveGenerator.Perft(state, 1));
        Assert.Equal(72, MoveGenerator.Perft(state, 2));
        Assert.Equal(0, MoveGenerator.Perft(state, 3));
        Assert.Equal(original, state);
    }

    [Fact]
    public void PerftTraversesThreeRounds() {
        var state = State.Full(3);

        Assert.Equal(27, MoveGenerator.Perft(state, 1));
        Assert.Equal(216, MoveGenerator.Perft(state, 2));
        Assert.Equal(216, MoveGenerator.Perft(state, 3));
    }

    [Fact]
    public void PerftRejectsNegativeDepthAndReportsOverflow() {
        Assert.Throws<ArgumentOutOfRangeException>(() => MoveGenerator.Perft(State.Full(2), -1));
        Assert.Throws<OverflowException>(() => MoveGenerator.Perft(State.Full(16), 6));
    }
}