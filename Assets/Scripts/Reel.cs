using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>
    /// One spinning reel. A vertical strip of symbol cells scrolls
    /// downwards, wraps around, and eases out so the chosen symbol
    /// stops exactly on the centre (payline) row.
    /// The reel is built entirely in code by <see cref="GameBootstrap"/>,
    /// so the scene needs no manual setup.
    /// </summary>
    public sealed class Reel : MonoBehaviour
    {
        private const int VisibleCells = 3;
        private const int StripCells = 7; // extra cells above/below for smooth wrapping

        private RectTransform strip;
        private Image[] cellBackgrounds;
        private Text[] cellLabels;
        private SlotSymbol[] cellSymbols;
        private float cellHeight;
        private float stripOffset; // how far the strip has scrolled, in pixels

        public SlotSymbol CurrentSymbol { get; private set; }

        /// <summary>Creates the reel visuals inside the given parent.</summary>
        public static Reel Create(RectTransform parent, Vector2 position, Vector2 size, Font font)
        {
            var reelObject = new GameObject("Reel", typeof(RectTransform), typeof(Image), typeof(Mask));
            reelObject.transform.SetParent(parent, false);

            RectTransform rect = reelObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            // Dark window behind the symbols; Mask clips the scrolling strip.
            reelObject.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.12f);
            reelObject.GetComponent<Mask>().showMaskGraphic = true;

            Reel reel = reelObject.AddComponent<Reel>();
            reel.BuildStrip(size, font);
            reel.SetSymbol(SlotSymbol.Cherry);
            return reel;
        }

        private void BuildStrip(Vector2 size, Font font)
        {
            cellHeight = size.y / VisibleCells;
            cellBackgrounds = new Image[StripCells];
            cellLabels = new Text[StripCells];
            cellSymbols = new SlotSymbol[StripCells];

            var stripObject = new GameObject("Strip", typeof(RectTransform));
            stripObject.transform.SetParent(transform, false);
            strip = stripObject.GetComponent<RectTransform>();
            strip.anchorMin = strip.anchorMax = new Vector2(0.5f, 0.5f);
            strip.sizeDelta = new Vector2(size.x, cellHeight * StripCells);

            for (int i = 0; i < StripCells; i++)
            {
                var cellObject = new GameObject("Cell" + i, typeof(RectTransform), typeof(Image));
                cellObject.transform.SetParent(strip, false);
                RectTransform cellRect = cellObject.GetComponent<RectTransform>();
                cellRect.anchorMin = cellRect.anchorMax = new Vector2(0.5f, 0.5f);
                cellRect.sizeDelta = new Vector2(size.x - 16f, cellHeight - 14f);
                cellBackgrounds[i] = cellObject.GetComponent<Image>();

                var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
                labelObject.transform.SetParent(cellObject.transform, false);
                RectTransform labelRect = labelObject.GetComponent<RectTransform>();
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = Vector2.zero;
                labelRect.offsetMax = Vector2.zero;

                Text label = labelObject.GetComponent<Text>();
                label.font = font;
                label.alignment = TextAnchor.MiddleCenter;
                label.fontStyle = FontStyle.Bold;
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = 14;
                label.resizeTextMaxSize = 64;
                cellLabels[i] = label;
            }

            LayoutCells();
        }

        /// <summary>Shows a symbol on the payline without animation.</summary>
        public void SetSymbol(SlotSymbol symbol)
        {
            CurrentSymbol = symbol;
            stripOffset = 0f;
            for (int i = 0; i < StripCells; i++)
                AssignCell(i, RandomSymbol());
            AssignCell(CentreIndex, symbol);
            LayoutCells();
        }

        /// <summary>
        /// Spins the reel and lands on <paramref name="target"/>.
        /// Speed starts fast and eases out; <paramref name="delay"/>
        /// staggers the reels so they stop left to right.
        /// </summary>
        public IEnumerator SpinTo(SlotSymbol target, float duration, float delay)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            float elapsed = 0f;
            float totalScroll = cellHeight * StripCells * 3f; // several full loops
            float startOffset = stripOffset;
            bool targetPlaced = false;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f); // ease-out cubic
                stripOffset = startOffset + totalScroll * eased;

                // Near the end, place the target so it arrives on the payline.
                if (!targetPlaced && t > 0.75f)
                {
                    AssignCell(CentreIndex, target);
                    targetPlaced = true;
                }

                WrapCells();
                LayoutCells();
                yield return null;
            }

            CurrentSymbol = target;
            stripOffset = 0f;
            AssignCell(CentreIndex, target);
            LayoutCells();
        }

        /// <summary>Briefly pulses the winning cell. Called on a win.</summary>
        public IEnumerator HighlightWin()
        {
            Image cell = cellBackgrounds[CentreIndex];
            Color original = cell.color;
            for (int pulse = 0; pulse < 3; pulse++)
            {
                cell.color = Color.white;
                yield return new WaitForSeconds(0.15f);
                cell.color = original;
                yield return new WaitForSeconds(0.15f);
            }
        }

        private int CentreIndex => StripCells / 2;

        private void AssignCell(int index, SlotSymbol symbol)
        {
            cellSymbols[index] = symbol;
            SymbolData data = SymbolLibrary.Get(symbol);
            cellBackgrounds[index].color = data.Background;
            cellLabels[index].text = data.Glyph;
            cellLabels[index].color = data.Foreground;
        }

        /// <summary>
        /// When the strip has scrolled by a full cell, move every symbol
        /// one cell down and deal a fresh random symbol at the top.
        /// This creates the endless-reel illusion.
        /// </summary>
        private void WrapCells()
        {
            while (stripOffset >= cellHeight)
            {
                stripOffset -= cellHeight;
                for (int i = StripCells - 1; i > 0; i--)
                    AssignCell(i, cellSymbols[i - 1]);
                AssignCell(0, RandomSymbol());
            }
        }

        private void LayoutCells()
        {
            for (int i = 0; i < StripCells; i++)
            {
                float y = (CentreIndex - i) * cellHeight - stripOffset;
                cellBackgrounds[i].rectTransform.anchoredPosition = new Vector2(0f, y);
            }
        }

        private static SlotSymbol RandomSymbol()
        {
            int roll = Random.Range(0, SymbolLibrary.TotalWeight);
            foreach (SymbolData data in SymbolLibrary.All)
            {
                roll -= data.Weight;
                if (roll < 0)
                    return data.Symbol;
            }
            return SlotSymbol.Cherry;
        }
    }
}
