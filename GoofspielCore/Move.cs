namespace GoofspielCore;

/// <summary>
/// Represents a move done by a single player, ei bidding a hidden card.
/// </summary>
/// <param name="Card">Value of the bid card</param>
public readonly record struct SingleMove(byte Card);

/// <summary>
/// Represents a move done by both players, ei each bidding a hidden card.
/// </summary>
/// <param name="CardA">Card bid by the first player</param>
/// <param name="CardB">Card bid by the second player</param>
public readonly record struct SimultaneousMove(SingleMove CardA, SingleMove CardB);
