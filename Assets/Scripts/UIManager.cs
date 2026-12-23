using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>
    /// Owns every on-screen label and button. Built in code by
    /// <see cref="GameBootstrap"/> and wired to <see cref="SlotMachine"/>
    /// events, so the UI always reflects the game state.
    /// </summary>
    public sealed class UIManager : MonoBehaviour
    {
        private SlotMachine machine;
        private Text balanceText;
        private Text betText;
        private Text freeSpinsText;
        private Text messageText;
        private Button spinButton;
        private Button betUpButton;
        private Button betDownButton;

        public void Initialise(SlotMachine slotMachine, Font font, RectTransform canvasRoot)
        {
            machine = slotMachine;

            CreateText(canvasRoot, font, "LUCKY REELS", 64, FontStyle.Bold,
                new Vector2(0f, 330f), new Vector2(900f, 90f), new Color(1f, 0.85f, 0.25f));

            balanceText = CreateText(canvasRoot, font, string.Empty, 36, FontStyle.Bold,
                new Vector2(-320f, 245f), new Vector2(360f, 55f), Color.white);
            freeSpinsText = CreateText(canvasRoot, font, string.Empty, 36, FontStyle.Bold,
                new Vector2(320f, 245f), new Vector2(360f, 55f), new Color(0.45f, 1f, 0.6f));

            messageText = CreateText(canvasRoot, font, string.Empty, 34, FontStyle.Bold,
                new Vector2(0f, -215f), new Vector2(1000f, 60f), Color.white);

            betText = CreateText(canvasRoot, font, string.Empty, 36, FontStyle.Bold,
                new Vector2(0f, -300f), new Vector2(300f, 60f), Color.white);

            betDownButton = CreateButton(canvasRoot, font, "-", new Vector2(-190f, -300f),
                new Vector2(80f, 70f), new Color(0.35f, 0.35f, 0.45f));
            betUpButton = CreateButton(canvasRoot, font, "+", new Vector2(190f, -300f),
                new Vector2(80f, 70f), new Color(0.35f, 0.35f, 0.45f));
            spinButton = CreateButton(canvasRoot, font, "SPIN", new Vector2(0f, -405f),
                new Vector2(340f, 95f), new Color(0.85f, 0.25f, 0.20f));

            betDownButton.onClick.AddListener(machine.DecreaseBet);
            betUpButton.onClick.AddListener(machine.IncreaseBet);
            spinButton.onClick.AddListener(machine.Spin);

            CreateText(canvasRoot, font,
                "Three of a kind wins. WILD substitutes for any symbol.\n" +
                "Cherry x5   Lemon x8   Bell x12   Star x20   Diamond x40   7 x100   Wild x150",
                24, FontStyle.Normal, new Vector2(0f, -505f), new Vector2(1100f, 80f),
                new Color(0.85f, 0.85f, 0.9f));

            machine.StateChanged += Refresh;
            machine.MessageChanged += ShowMessage;
            Refresh();
        }

        private void Refresh()
        {
            balanceText.text = "Coins: " + machine.Balance;
            betText.text = "Bet: " + machine.Bet;
            freeSpinsText.text = "Free spins: " + machine.FreeSpins;

            bool interactable = !machine.IsSpinning;
            spinButton.interactable = interactable;
            betUpButton.interactable = interactable;
            betDownButton.interactable = interactable;
        }

        private void ShowMessage(string message) => messageText.text = message;

        private static Text CreateText(RectTransform parent, Font font, string content,
            int fontSize, FontStyle style, Vector2 position, Vector2 size, Color color)
        {
            var textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }

        private static Button CreateButton(RectTransform parent, Font font, string label,
            Vector2 position, Vector2 size, Color color)
        {
            var buttonObject = new GameObject("Button_" + label,
                typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            buttonObject.GetComponent<Image>().color = color;

            Text text = CreateText(rect, font, label, 40, FontStyle.Bold,
                Vector2.zero, size, Color.white);
            text.raycastTarget = false;
            return buttonObject.GetComponent<Button>();
        }
    }
}
