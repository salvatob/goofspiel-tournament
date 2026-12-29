namespace GoofspielCore.Players;

public interface IPlayer {
    // prize is a number since it will eventually be summed up in escrow tie bids
    ValueTask<SingleMove> ChooseMoveAsync(State state, byte currentPrize, CancellationToken cancellationToken);
}