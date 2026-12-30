using System.Diagnostics;
using GoofspielCore;

internal class Program {
    public static int Main(string[] args) {
        if (args.Length > 2) {
            return PrintUsage();
        }

        var cardCount = 13;
        var depth = 5;

        try {
            var stopwatch = Stopwatch.StartNew();
            var nodes = MoveGenerator.Perft(State.Full(cardCount), depth);
            stopwatch.Stop();
            Console.WriteLine(FormattableString.Invariant($"Perft with {cardCount} cards at depth {depth}: {nodes:N0}"));
            Console.WriteLine(FormattableString.Invariant($"Elapsed: {stopwatch.Elapsed.TotalSeconds:G9} seconds"));
            Console.WriteLine(stopwatch.ElapsedTicks == 0
                ? "Nodes per second: n/a"
                : FormattableString.Invariant($"Nodes per second: {nodes / stopwatch.Elapsed.TotalSeconds:N0}"));
            return 0;
        }
        catch (OverflowException) {
            Console.Error.WriteLine("Perft node count exceeds the supported 64-bit range.");
            return 1;
        }
    }

    private static int PrintUsage() {
        Console.Error.WriteLine("Usage: GoofSpielConsole [card-count (0-16)] [depth (non-negative)]");
        return 1;
    }
}