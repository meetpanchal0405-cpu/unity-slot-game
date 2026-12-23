using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotGame
{
    /// <summary>
    /// Entry point. Builds the whole game (canvas, reels, UI, machine)
    /// in code when the scene loads, so pressing Play in the
    /// MainScene works with zero manual setup in the Editor.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (FindObjectOfType<GameBootstrap>() != null)
                return;
            new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            RectTransform canvasRoot = CreateCanvas();
            CreateBackground(canvasRoot);
            CreatePayline(canvasRoot);

            // Three reels side by side, centred on the payline.
            Reel[] reels = new Reel[3];
            Vector2 reelSize = new Vector2(230f, 360f);
            for (int i = 0; i < reels.Length; i++)
            {
                float x = (i - 1) * (reelSize.x + 30f);
                reels[i] = Reel.Create(canvasRoot, new Vector2(x, 0f), reelSize, font);
            }

            var machineObject = new GameObject("SlotMachine");
            SlotMachine machine = machineObject.AddComponent<SlotMachine>();

            var uiObject = new GameObject("UIManager");
            UIManager ui = uiObject.AddComponent<UIManager>();
            ui.Initialise(machine, font, canvasRoot);

            machine.Initialise(reels);
        }

        private static RectTransform CreateCanvas()
        {
            var canvasObject = new GameObject("Canvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            if (FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem",
                    typeof(EventSystem), typeof(StandaloneInputModule));
            }

            return canvasObject.GetComponent<RectTransform>();
        }

        private static void CreateBackground(RectTransform parent)
        {
            var background = new GameObject("Background", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(parent, false);
            RectTransform rect = background.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            background.GetComponent<Image>().color = new Color(0.10f, 0.07f, 0.20f);
        }

        /// <summary>Gold line through the centre row: the payline.</summary>
        private static void CreatePayline(RectTransform parent)
        {
            var line = new GameObject("Payline", typeof(RectTransform), typeof(Image));
            line.transform.SetParent(parent, false);
            RectTransform rect = line.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(840f, 6f);
            Image image = line.GetComponent<Image>();
            image.color = new Color(1f, 0.85f, 0.25f, 0.9f);
            image.raycastTarget = false;
        }
    }
}
