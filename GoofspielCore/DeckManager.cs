using System.Numerics;

namespace GoofspielCore;

public readonly record struct Card<T>(T Value)
    where T : unmanaged, INumber<T>;


public class DeckManager {
    // public    
}
