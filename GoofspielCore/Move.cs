namespace GoofspielCore;

public readonly record struct SideMove(byte Card);

public readonly record struct SimultaneousMove(SideMove CardA, SideMove CardB);
