using System;
using System.Collections;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// Game state and spin flow: balance, bet, free spins, RNG outcome,
    /// reel animation timing and payout. UI lives in <see cref="UIManager"/>;
    /// this class only raises events, keeping logic and presentation apart.
    /// </summary>
    public sealed class SlotMachine : MonoBehaviour
    {
        private const int StartingBalance = 1000;
        private const int MinBet = 10;
        private const int MaxBet = 100;
        private const int BetStep = 10;

        private Reel[] reels;
        private System.Random rng;

        public int Balance { get; private set; }
        public int Bet { get; private set; }
        public int FreeSpins { get; private set; }
        public bool IsSpinning { get; private set; }

        /// <summary>Raised whenever balance/bet/free-spins change.</summary>
        public event Action StateChanged;
        /// <summary>Raised with a message for the player (win, loss, etc.).</summary>
        public event Action<string> MessageChanged;

        public void Initialise(Reel[] machineReels)
        {
            reels = machineReels;
            // Seed once from time; every spin then draws from this generator,
            // which is the correct way to get unpredictable, fair outcomes.
            rng = new System.Random(Guid.NewGuid().GetHashCode());
            Balance = StartingBalance;
            Bet = MinBet;
            FreeSpins = 0;
            RaiseStateChanged();
            MessageChanged?.Invoke("Press SPIN or hit Space!");
        }

        public void IncreaseBet() => ChangeBet(BetStep);
        public void DecreaseBet() => ChangeBet(-BetStep);

        private void ChangeBet(int delta)
        {
            if (IsSpinning)
                return;
            Bet = Mathf.Clamp(Bet + delta, MinBet, MaxBet);
            RaiseStateChanged();
        }

        public void Spin()
        {
            if (IsSpinning)
                return;

            bool usingFreeSpin = FreeSpins > 0;
            if (!usingFreeSpin && Balance < Bet)
            {
                MessageChanged?.Invoke("Not enough coins! Lower the bet.");
                return;
            }

            if (usingFreeSpin)
                FreeSpins--;
            else
                Balance -= Bet;

            StartCoroutine(SpinRoutine(usingFreeSpin));
        }

        private IEnumerator SpinRoutine(bool wasFreeSpin)
        {
            IsSpinning = true;
            RaiseStateChanged();
            MessageChanged?.Invoke(wasFreeSpin ? "Free spin!" : "Spinning...");

            // Decide the outcome first with the RNG, then animate to it.
            SlotSymbol[] outcome = new SlotSymbol[reels.Length];
            for (int i = 0; i < reels.Length; i++)
                outcome[i] = DrawSymbol();

            // Start all reels together; each stops a little later than
            // the previous one for the classic left-to-right reveal.
            Coroutine[] running = new Coroutine[reels.Length];
            for (int i = 0; i < reels.Length; i++)
                running[i] = StartCoroutine(reels[i].SpinTo(outcome[i], 1.6f + i * 0.45f, 0f));

            foreach (Coroutine coroutine in running)
                yield return coroutine;

            SpinResult result = PayoutTable.Evaluate(outcome, Bet);
            if (result.IsWin)
            {
                Balance += result.Payout;
                FreeSpins += result.FreeSpinsWon;
                string bonus = result.FreeSpinsWon > 0
                    ? " + " + result.FreeSpinsWon + " free spin(s)!"
                    : string.Empty;
                MessageChanged?.Invoke(
                    "WIN! Three " + SymbolLibrary.Get(result.WinningSymbol).DisplayName +
                    " pays " + result.Payout + " coins!" + bonus);

                foreach (Reel reel in reels)
                    StartCoroutine(reel.HighlightWin());
                yield return new WaitForSeconds(0.95f);
            }
            else
            {
                MessageChanged?.Invoke("No win. Spin again!");
            }

            if (Balance < MinBet && FreeSpins == 0)
            {
                Balance = StartingBalance;
                MessageChanged?.Invoke("Out of coins - refilled to " + StartingBalance + ". Good luck!");
            }

            IsSpinning = false;
            RaiseStateChanged();
        }

        /// <summary>Weighted random draw: rare symbols (Seven, Wild)
        /// land less often because their weight is smaller.</summary>
        private SlotSymbol DrawSymbol()
        {
            int roll = rng.Next(0, SymbolLibrary.TotalWeight);
            foreach (SymbolData data in SymbolLibrary.All)
            {
                roll -= data.Weight;
                if (roll < 0)
                    return data.Symbol;
            }
            return SlotSymbol.Cherry;
        }

        private void RaiseStateChanged() => StateChanged?.Invoke();

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Spin();
        }
    }
}
