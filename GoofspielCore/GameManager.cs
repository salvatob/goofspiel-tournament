using GoofspielCore.Players;

namespace GoofspielCore;

public sealed class GameManager {
    private readonly IPlayer _playerA;
    private readonly IPlayer _playerB;
    private readonly IDeckManager _deckManager = new RandomDeckManager();
    private readonly BidResolver _bidResolver = new();
    private State _state = State.Full(13);
    private int _scoreDiff = 0;
    
    public GameManager(IPlayer playerA, IPlayer playerB, IDeckManager deckManager, State initialState) {
        _playerA = playerA;
        _playerB = playerB;
        _deckManager = deckManager;
        _state = initialState;
    }

    public async ValueTask<int> PlayAsync(CancellationToken ct) {
        while (!_state.IsTerminal) {
            var prize = _deckManager.DrawNextPrize(ref _state);
            
            // TODO looks kinda weird might need to test and fix
            var bidA = await _playerA.ChooseMoveAsync(_state, prize.Value, ct);
            var bidB = await _playerB.ChooseMoveAsync(_state, prize.Value, ct);

            var move = new SimultaneousMove(bidA, bidB);

            _scoreDiff += _bidResolver.Resolve(ref _state, move, prize.Value);
        }

        return _scoreDiff;
    }
}