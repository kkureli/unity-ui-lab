using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UILab
{
    public static class UiLabBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindAnyObjectByType<ScreenFlowController>() != null) return;

            EnsureEventSystem();

            var root = new GameObject("UILabRoot");
            var flow = root.AddComponent<ScreenFlowController>();

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(root.transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            var mainMenu = CreatePanel(canvasGo.transform, "MainMenu", new Color(0.10f, 0.12f, 0.18f, 0.96f));
            CreateText(mainMenu.transform, "Title", "Unity UI Lab", 48, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.72f), new Vector2(800, 100));
            CreateText(mainMenu.transform, "Subtitle", "Main Menu → Play → Pause → Restart", 26, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.62f), new Vector2(900, 60));
            var playBtn = CreateButton(mainMenu.transform, "PlayButton", "Play",
                new Vector2(0.5f, 0.42f), new Vector2(320, 90), new Color(0.20f, 0.60f, 0.35f));

            var hud = CreatePanel(canvasGo.transform, "HUD", new Color(0f, 0f, 0f, 0f));
            Object.Destroy(hud.GetComponent<Image>());
            var scoreText = CreateText(hud.transform, "Score", "Score: 0", 34, TextAnchor.UpperLeft,
                new Vector2(0.08f, 0.92f), new Vector2(400, 60));
            var scoreRt = scoreText.rectTransform;
            scoreRt.anchorMin = new Vector2(0f, 1f);
            scoreRt.anchorMax = new Vector2(0f, 1f);
            scoreRt.pivot = new Vector2(0f, 1f);
            scoreRt.anchoredPosition = new Vector2(40, -40);

            CreateText(hud.transform, "Hint", "SPACE = +1 score   |   ESC = pause", 24, TextAnchor.UpperCenter,
                new Vector2(0.5f, 0.88f), new Vector2(900, 50));

            var pauseBtn = CreateButton(hud.transform, "PauseButton", "Pause",
                new Vector2(0.85f, 0.92f), new Vector2(200, 70), new Color(0.85f, 0.55f, 0.15f));
            var pauseBtnRt = pauseBtn.GetComponent<RectTransform>();
            pauseBtnRt.anchorMin = new Vector2(1f, 1f);
            pauseBtnRt.anchorMax = new Vector2(1f, 1f);
            pauseBtnRt.pivot = new Vector2(1f, 1f);
            pauseBtnRt.anchoredPosition = new Vector2(-40, -30);

            var pause = CreatePanel(canvasGo.transform, "PauseOverlay", new Color(0f, 0f, 0f, 0.75f));
            CreateText(pause.transform, "PausedTitle", "Paused", 52, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.68f), new Vector2(600, 90));
            var resumeBtn = CreateButton(pause.transform, "ResumeButton", "Resume",
                new Vector2(0.5f, 0.48f), new Vector2(320, 90), new Color(0.20f, 0.55f, 0.95f));
            var restartBtn = CreateButton(pause.transform, "RestartButton", "Restart",
                new Vector2(0.5f, 0.36f), new Vector2(320, 90), new Color(0.55f, 0.35f, 0.85f));
            var menuBtn = CreateButton(pause.transform, "MenuButton", "Main Menu",
                new Vector2(0.5f, 0.24f), new Vector2(320, 90), new Color(0.55f, 0.20f, 0.25f));

            flow.Bind(mainMenu, hud, pause, scoreText);

            playBtn.GetComponent<Button>().onClick.AddListener(flow.StartGame);
            pauseBtn.GetComponent<Button>().onClick.AddListener(flow.Pause);
            resumeBtn.GetComponent<Button>().onClick.AddListener(flow.Resume);
            restartBtn.GetComponent<Button>().onClick.AddListener(flow.Restart);
            menuBtn.GetComponent<Button>().onClick.AddListener(flow.QuitToMenu);
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem));
            var inputSystemUi = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemUi != null) es.AddComponent(inputSystemUi);
            else es.AddComponent<StandaloneInputModule>();
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor align, Vector2 anchorCenter, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorCenter;
            rt.anchorMax = anchorCenter;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;

            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = align;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static GameObject CreateButton(Transform parent, string name, string label, Vector2 anchorCenter, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorCenter;
            rt.anchorMax = anchorCenter;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = color;

            var labelText = CreateText(go.transform, "Label", label, 30, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), size);
            var lrt = labelText.rectTransform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            return go;
        }
    }
}
