using GoofspielCore.Players;

namespace GoofspielCore;

public class GameManager {
    private IPlayer _playerA;
    private IPlayer _playerB;
    private DeckManager _deck;
    private State _state;


    public async Task PlayAsync(CancellationToken ct) {
        await Task.Delay(1000, ct);
    }
}