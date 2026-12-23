namespace SlotGame
{
    /// <summary>Result of evaluating one finished spin.</summary>
    public sealed class SpinResult
    {
        public SlotSymbol[] LandedSymbols { get; }
        public bool IsWin { get; }
        public SlotSymbol WinningSymbol { get; }
        public int Payout { get; }       // coins won (0 on a loss)
        public int FreeSpinsWon { get; } // bonus feature

        public SpinResult(SlotSymbol[] landedSymbols, bool isWin,
            SlotSymbol winningSymbol, int payout, int freeSpinsWon)
        {
            LandedSymbols = landedSymbols;
            IsWin = isWin;
            WinningSymbol = winningSymbol;
            Payout = payout;
            FreeSpinsWon = freeSpinsWon;
        }
    }

    /// <summary>
    /// Pure win-evaluation logic, kept separate from the MonoBehaviours
    /// so it is easy to read and unit-test.
    ///
    /// Rules:
    /// - The player wins when all three reels show the same symbol.
    /// - WILD substitutes for any other symbol.
    /// - Three WILDs pay the top prize and award 3 free spins.
    /// - Any other win that uses a WILD awards 1 free spin (bonus).
    /// </summary>
    public static class PayoutTable
    {
        public static SpinResult Evaluate(SlotSymbol[] landed, int bet)
        {
            int wildCount = 0;
            SlotSymbol? matched = null;

            foreach (SlotSymbol symbol in landed)
            {
                if (symbol == SlotSymbol.Wild)
                {
                    wildCount++;
                }
                else if (matched == null)
                {
                    matched = symbol;
                }
                else if (matched.Value != symbol)
                {
                    // Two different non-wild symbols: cannot be a win.
                    return new SpinResult(landed, false, landed[0], 0, 0);
                }
            }

            // All three reels agree (wilds count as the matched symbol).
            SlotSymbol winning = matched ?? SlotSymbol.Wild;
            int multiplier = SymbolLibrary.Get(winning).PayoutMultiplier;
            int payout = bet * multiplier;
            int freeSpins = wildCount == landed.Length ? 3 : (wildCount > 0 ? 1 : 0);

            return new SpinResult(landed, true, winning, payout, freeSpins);
        }
    }
}
