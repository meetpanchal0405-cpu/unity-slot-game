using UnityEngine;

namespace SlotGame
{
    /// <summary>All symbols that can land on a reel.</summary>
    public enum SlotSymbol
    {
        Cherry,
        Lemon,
        Bell,
        Star,
        Diamond,
        Seven,
        Wild
    }

    /// <summary>
    /// Static description of one symbol: how it looks on screen,
    /// how often it appears (weight) and what three of a kind pays.
    /// Keeping this data in one place makes balancing easy.
    /// </summary>
    public sealed class SymbolData
    {
        public SlotSymbol Symbol { get; }
        public string DisplayName { get; }
        public string Glyph { get; }        // short text drawn inside the cell
        public Color Background { get; }
        public Color Foreground { get; }
        public int Weight { get; }          // higher weight = lands more often
        public int PayoutMultiplier { get; } // three of a kind pays bet x this

        public SymbolData(SlotSymbol symbol, string displayName, string glyph,
            Color background, Color foreground, int weight, int payoutMultiplier)
        {
            Symbol = symbol;
            DisplayName = displayName;
            Glyph = glyph;
            Background = background;
            Foreground = foreground;
            Weight = weight;
            PayoutMultiplier = payoutMultiplier;
        }
    }

    /// <summary>The symbol set used by the machine. Replace glyphs/colors
    /// with sprite artwork here if custom assets become available.</summary>
    public static class SymbolLibrary
    {
        public static readonly SymbolData[] All =
        {
            new SymbolData(SlotSymbol.Cherry,  "Cherry",  "CHERRY",  new Color(0.85f, 0.20f, 0.25f), Color.white, 30, 5),
            new SymbolData(SlotSymbol.Lemon,   "Lemon",   "LEMON",   new Color(0.95f, 0.80f, 0.15f), Color.black, 26, 8),
            new SymbolData(SlotSymbol.Bell,    "Bell",    "BELL",    new Color(0.95f, 0.55f, 0.10f), Color.white, 20, 12),
            new SymbolData(SlotSymbol.Star,    "Star",    "STAR",    new Color(0.25f, 0.45f, 0.90f), Color.white, 14, 20),
            new SymbolData(SlotSymbol.Diamond, "Diamond", "DIAMOND", new Color(0.15f, 0.75f, 0.80f), Color.white, 7, 40),
            new SymbolData(SlotSymbol.Seven,   "Seven",   "7",       new Color(0.55f, 0.15f, 0.70f), Color.white, 2, 100),
            new SymbolData(SlotSymbol.Wild,    "Wild",    "WILD",    new Color(0.10f, 0.65f, 0.30f), Color.white, 1, 150),
        };

        public static SymbolData Get(SlotSymbol symbol)
        {
            foreach (SymbolData data in All)
            {
                if (data.Symbol == symbol)
                    return data;
            }
            return All[0];
        }

        public static int TotalWeight
        {
            get
            {
                int total = 0;
                foreach (SymbolData data in All)
                    total += data.Weight;
                return total;
            }
        }
    }
}
