using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Runtime-built pause and ending overlay for the gameplay scene.
/// Keeps both states in one controller so Time.timeScale and panels cannot conflict.
/// </summary>
public class GameplayMenuController : MonoBehaviour
{
    private const string MainMenuScene = "Mains";
    private const string GameplayScene = "Room";

    private static readonly Color PanelColor = new Color(0.018f, 0.042f, 0.068f, 0.985f);
    private static readonly Color EdgeColor = new Color(0.2f, 0.7f, 0.88f, 0.55f);
    private static readonly Color Cyan = new Color(0.12f, 0.85f, 1f, 1f);
    private static readonly Color HeadingColor = new Color(0.92f, 1f, 1f, 1f);
    private static readonly Color TextColor = new Color(0.78f, 0.92f, 1f, 1f);
    private static readonly Color ButtonNormal = new Color(0.035f, 0.34f, 0.45f, 0.96f);
    private static readonly Color ButtonHighlight = new Color(0.06f, 0.58f, 0.72f, 1f);
    private static readonly Color ButtonPressed = new Color(0.3f, 0.88f, 1f, 1f);

    private GameObject dimmer;
    private GameObject pausePanel;
    private GameObject endingPanel;
    private TMP_Text pauseStatus;
    private Button resumeButton;
    private Button playAgainButton;
    private bool isEnding;

    public static bool IsMenuOpen { get; private set; }

    private void Awake()
    {
        BuildUI();
        SetPanelsVisible(false, false);
        IsMenuOpen = false;
        MapManager.ReachedEnd += OnReachedEnd;
    }

    private void OnDestroy()
    {
        MapManager.ReachedEnd -= OnReachedEnd;
        if (IsMenuOpen || isEnding) Time.timeScale = 1f;
        IsMenuOpen = false;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (isEnding) return;
        if (IsMenuOpen) Resume();
        else ShowPause();
    }

    /// <summary>Called by MapManager.Start so the gameplay scene always has one menu.</summary>
    public static void EnsureInScene()
    {
        if (FindAnyObjectByType<GameplayMenuController>() != null) return;

        var go = new GameObject("GameplayMenu");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<GameplayMenuController>();
    }

    public void ShowPause()
    {
        if (isEnding) return;
        GameAudio.PlayUiClick();
        Time.timeScale = 0f;
        IsMenuOpen = true;

        var maps = FindAnyObjectByType<MapManager>();
        if (maps != null && pauseStatus != null)
        {
            int mapNumber = Mathf.Clamp(maps.CurrentMapNumber, 1, 3);
            pauseStatus.text = "CURRENT NODE // MAP " + mapNumber + " OF 3   |   ESC TO RESUME";
        }

        SetPanelsVisible(true, false);
        SelectFirst(resumeButton);
    }

    public void Resume()
    {
        if (isEnding) return;
        GameAudio.PlayUiClick();
        Time.timeScale = 1f;
        IsMenuOpen = false;
        SetPanelsVisible(false, false);
    }

    public void RestartMap()
    {
        GameAudio.PlayUiClick();
        var maps = FindAnyObjectByType<MapManager>();
        if (maps != null) maps.SaveCheckpoint();
        Time.timeScale = 1f;
        IsMenuOpen = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PlayAgain()
    {
        GameAudio.PlayUiClick();
        GameProgress.Clear();
        Time.timeScale = 1f;
        IsMenuOpen = false;
        isEnding = false;
        SceneManager.LoadScene(GameplayScene);
    }

    public void ReturnToMainMenu()
    {
        GameAudio.PlayUiClick();
        Time.timeScale = 1f;
        IsMenuOpen = false;
        isEnding = false;
        SceneManager.LoadScene(MainMenuScene);
    }

    private void OnReachedEnd()
    {
        if (isEnding) return;
        isEnding = true;
        IsMenuOpen = true;
        Time.timeScale = 0f;
        SetPanelsVisible(false, true);
        GameAudio.PlayVictory();
        SelectFirst(playAgainButton);
    }

    private void SetPanelsVisible(bool pause, bool ending)
    {
        if (dimmer) dimmer.SetActive(pause || ending);
        if (pausePanel) pausePanel.SetActive(pause);
        if (endingPanel) endingPanel.SetActive(ending);
    }

    private static void SelectFirst(Button button)
    {
        if (button == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private static Sprite whiteSprite;

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;
        var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        var pixels = new Color32[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
        texture.SetPixels32(pixels);
        texture.Apply();
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f));
        return whiteSprite;
    }

    private void BuildUI()
    {
        Sprite sprite = GetWhiteSprite();
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

        dimmer = AddFullScreenImage(transform, new Color(0f, 0.02f, 0.04f, 0.78f), true).gameObject;

        pausePanel = BuildPanel("PausePanel", transform, sprite, font);
        BuildHeading(pausePanel.transform, "PAUSED", "SIGNAL LINK SUSPENDED", font);
        pauseStatus = AddText(pausePanel.transform, "Status",
            "CURRENT NODE // MAP 1 OF 3   |   ESC TO RESUME", 16, TextColor, font, TextAnchor.UpperCenter);
        SetRect(pauseStatus.rectTransform, new Vector2(0f, -146f), new Vector2(620f, 28f));
        resumeButton = CreateButton(pausePanel.transform, "RESUME", Resume, sprite, font, -205f);
        CreateButton(pausePanel.transform, "RESTART MAP", RestartMap, sprite, font, -281f);
        CreateButton(pausePanel.transform, "MAIN MENU", ReturnToMainMenu, sprite, font, -357f);

        endingPanel = BuildPanel("EndingPanel", transform, sprite, font);
        BuildHeading(endingPanel.transform, "SIGNAL RESTORED", "ALL RELAYS STABILIZED  //  TRANSMISSION COMPLETE", font);
        var endStatus = AddText(endingPanel.transform, "EndStatus",
            "DEEP SIGNAL  //  END OF TRANSMISSION", 16, Cyan, font, TextAnchor.UpperCenter);
        SetRect(endStatus.rectTransform, new Vector2(0f, -146f), new Vector2(620f, 28f));
        playAgainButton = CreateButton(endingPanel.transform, "PLAY AGAIN", PlayAgain, sprite, font, -205f);
        CreateButton(endingPanel.transform, "MAIN MENU", ReturnToMainMenu, sprite, font, -281f);
    }

    private static GameObject BuildPanel(string name, Transform parent, Sprite sprite, TMP_FontAsset font)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(720f, 500f);
        var image = panel.GetComponent<Image>();
        image.sprite = sprite;
        image.color = PanelColor;
        image.raycastTarget = true;

        AddEdge(panel.transform, "EdgeTop", new Vector2(0f, 249f), new Vector2(720f, 2f));
        AddEdge(panel.transform, "EdgeBottom", new Vector2(0f, -249f), new Vector2(720f, 2f));
        AddEdge(panel.transform, "EdgeLeft", new Vector2(-359f, 0f), new Vector2(2f, 500f));
        AddEdge(panel.transform, "EdgeRight", new Vector2(359f, 0f), new Vector2(2f, 500f));
        AddEdge(panel.transform, "Divider", new Vector2(0f, -124f), new Vector2(620f, 1f));

        var top = AddText(panel.transform, "Accent", "DEEP SIGNAL // NODE 07", 13, Cyan, font, TextAnchor.UpperCenter);
        SetRect(top.rectTransform, new Vector2(0f, -16f), new Vector2(620f, 20f));
        return panel;
    }

    private static void BuildHeading(Transform parent, string title, string subtitle, TMP_FontAsset font)
    {
        var heading = AddText(parent, "Heading", title, 40, HeadingColor, font, TextAnchor.MiddleCenter, true);
        SetRect(heading.rectTransform, new Vector2(0f, -68f), new Vector2(660f, 58f));

        var sub = AddText(parent, "Subtitle", subtitle, 17, Cyan, font, TextAnchor.MiddleCenter);
        SetRect(sub.rectTransform, new Vector2(0f, -110f), new Vector2(660f, 28f));
    }

    private static void AddEdge(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var edge = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        edge.transform.SetParent(parent, false);
        SetRect(edge.GetComponent<RectTransform>(), position, size);
        var image = edge.GetComponent<Image>();
        image.color = EdgeColor;
        image.raycastTarget = false;
    }

    private static Image AddFullScreenImage(Transform parent, Color color, bool raycast)
    {
        var go = new GameObject("Dimmer", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return image;
    }

    private static Button CreateButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick,
        Sprite sprite, TMP_FontAsset font, float y)
    {
        var go = new GameObject(label.Replace(" ", "") + "Button",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), new Vector2(0f, y), new Vector2(440f, 58f));

        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = Color.white;
        image.raycastTarget = true;

        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = ButtonNormal;
        colors.highlightedColor = ButtonHighlight;
        colors.pressedColor = ButtonPressed;
        colors.selectedColor = ButtonHighlight;
        colors.disabledColor = new Color(0.1f, 0.15f, 0.2f, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        var text = AddText(go.transform, "Label", label, 23, HeadingColor, font, TextAnchor.MiddleCenter, true);
        SetRect(text.rectTransform, Vector2.zero, new Vector2(440f, 58f));
        return button;
    }

    private static TMP_Text AddText(Transform parent, string name, string content, int size, Color color,
        TMP_FontAsset font, TextAnchor anchor, bool bold = false)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        if (font != null) text.font = font;
        text.text = content;
        text.fontSize = size;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.color = color;
        text.alignment = anchor == TextAnchor.MiddleCenter ? TextAlignmentOptions.Center
            : TextAlignmentOptions.Top;
        text.raycastTarget = false;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
