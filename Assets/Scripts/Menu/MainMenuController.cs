using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeepSignal.Menu
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;

        [Header("Scene")]
        [SerializeField] private string gameplaySceneName = "Room";

        [Header("Transitions")]
        [SerializeField] private GameObject defaultSelected;
        [SerializeField] private float panelFadeInDuration = 0.18f;
        [SerializeField] private float panelFadeOutDuration = 0.12f;
        [SerializeField] private float panelStartScale = 0.985f;
        [SerializeField] private float panelSlideOffset = 14f;

        [Header("Responsive Layout")]
        [SerializeField] private Vector2 referenceResolution = new Vector2(1920f, 1080f);
        [SerializeField] private float screenMatchWidthOrHeight = 0.5f;

        private CanvasScaler _canvasScaler;
        private RectTransform _canvasRect;
        private Vector2 _lastCanvasSize = new Vector2(-1f, -1f);

        private RectTransform _portalRect;
        private RectTransform _portalCaptionRect;
        private RectTransform _ambientGlowRect;
        private MenuAmbientMotion _ambientGlowMotion;
        private RectTransform _scanLineRect;
        private RectTransform _commandLabelRect;

        private Vector2 _mainDesignPosition;
        private float _mainDesignHeight;
        private float _commandLabelGapAbovePanel;
        private Vector2 _commandLabelDesignPosition;
        private Vector2 _portalDesignPosition;
        private Vector2 _portalCaptionDesignPosition;
        private Vector2 _ambientGlowDesignPosition;
        private Vector2 _ambientGlowDesignSize;
        private float _scanLineDesignHeight;

        private CanvasGroup _mainGroup;
        private CanvasGroup _settingsGroup;
        private CanvasGroup _creditsGroup;
        private RectTransform _mainRect;
        private RectTransform _settingsRect;
        private RectTransform _creditsRect;
        private Vector2 _mainBasePosition;
        private Vector2 _settingsBasePosition;
        private Vector2 _creditsBasePosition;

        private GameObject _currentPanel;
        private Coroutine _transition;
        private bool _isLoading;

        private void Awake()
        {
            _mainGroup = EnsureGroup(mainMenuPanel);
            _settingsGroup = EnsureGroup(settingsPanel);
            _creditsGroup = EnsureGroup(creditsPanel);

            _mainRect = mainMenuPanel != null ? mainMenuPanel.transform as RectTransform : null;
            _settingsRect = settingsPanel != null ? settingsPanel.transform as RectTransform : null;
            _creditsRect = creditsPanel != null ? creditsPanel.transform as RectTransform : null;

            _mainBasePosition = _mainRect != null ? _mainRect.anchoredPosition : Vector2.zero;
            _settingsBasePosition = _settingsRect != null ? _settingsRect.anchoredPosition : Vector2.zero;
            _creditsBasePosition = _creditsRect != null ? _creditsRect.anchoredPosition : Vector2.zero;

            CaptureResponsiveLayout();

            PreparePanel(mainMenuPanel, _mainGroup, true);
            PreparePanel(settingsPanel, _settingsGroup, false);
            PreparePanel(creditsPanel, _creditsGroup, false);

            ResetRect(_mainRect, _mainBasePosition);
            ResetRect(_settingsRect, _settingsBasePosition);
            ResetRect(_creditsRect, _creditsBasePosition);

            _currentPanel = mainMenuPanel;
            GameAudio.ApplySavedVolume();
            SetupCheckpointUI();
            ApplyResponsiveLayout(GetCanvasSize());
        }

        private void Start()
        {
            // Keep selection empty on start so only the button the player actively chooses glows.
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void Update()
        {
            Vector2 size = GetCanvasSize();
            if (size.x <= 0f || size.y <= 0f) return;

            if (Mathf.Abs(size.x - _lastCanvasSize.x) > 0.5f || Mathf.Abs(size.y - _lastCanvasSize.y) > 0.5f)
            {
                ApplyResponsiveLayout(size);
            }
        }

        // ---------------------------------------------------------------
        // Responsive layout
        // ---------------------------------------------------------------

        private void CaptureResponsiveLayout()
        {
            Transform root = mainMenuPanel != null ? mainMenuPanel.transform.root : transform.root;

            _canvasRect = root as RectTransform;
            _canvasScaler = root != null ? root.GetComponent<CanvasScaler>() : null;
            if (_canvasScaler == null)
                _canvasScaler = FindAnyObjectByType<CanvasScaler>();
            if (_canvasScaler != null && _canvasRect == null)
                _canvasRect = _canvasScaler.transform as RectTransform;

            _mainDesignPosition = _mainBasePosition;
            _mainDesignHeight = _mainRect != null ? _mainRect.sizeDelta.y : 0f;

            _portalRect = FindChildRect(root, "Portal");
            _portalCaptionRect = FindChildRect(root, "PortalCaption");
            _ambientGlowRect = FindChildRect(root, "AmbientGlow");
            _scanLineRect = FindChildRect(root, "ScanLine");
            _commandLabelRect = FindChildRect(root, "CommandLabel");

            _ambientGlowMotion = _ambientGlowRect != null ? _ambientGlowRect.GetComponent<MenuAmbientMotion>() : null;

            _portalDesignPosition = _portalRect != null ? _portalRect.anchoredPosition : Vector2.zero;
            _portalCaptionDesignPosition = _portalCaptionRect != null ? _portalCaptionRect.anchoredPosition : Vector2.zero;
            _ambientGlowDesignPosition = _ambientGlowRect != null ? _ambientGlowRect.anchoredPosition : Vector2.zero;
            _ambientGlowDesignSize = _ambientGlowRect != null ? _ambientGlowRect.sizeDelta : Vector2.zero;
            _scanLineDesignHeight = _scanLineRect != null ? _scanLineRect.sizeDelta.y : 2f;
            _commandLabelDesignPosition = _commandLabelRect != null ? _commandLabelRect.anchoredPosition : Vector2.zero;

            _commandLabelGapAbovePanel = _commandLabelDesignPosition.y - _mainDesignPosition.y - _mainDesignHeight;
        }

        private Vector2 GetCanvasSize()
        {
            if (_canvasScaler != null && _canvasScaler.scaleFactor > 0f)
            {
                return new Vector2(Screen.width, Screen.height) / _canvasScaler.scaleFactor;
            }

            return _canvasRect != null ? _canvasRect.rect.size : Vector2.zero;
        }

        private void ApplyResponsiveLayout(Vector2 canvasSize)
        {
            if (_canvasScaler != null)
            {
                _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                _canvasScaler.referenceResolution = referenceResolution;
                _canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                _canvasScaler.matchWidthOrHeight = screenMatchWidthOrHeight;
            }

            if (canvasSize.x <= 0f || canvasSize.y <= 0f || referenceResolution.x <= 0f || referenceResolution.y <= 0f)
                return;

            _lastCanvasSize = canvasSize;

            float sx = canvasSize.x / referenceResolution.x;
            float sy = canvasSize.y / referenceResolution.y;

            if (_portalRect != null)
                _portalRect.anchoredPosition = new Vector2(_portalDesignPosition.x * sx, _portalDesignPosition.y * sy);

            if (_portalCaptionRect != null)
                _portalCaptionRect.anchoredPosition = new Vector2(_portalCaptionDesignPosition.x * sx, _portalCaptionDesignPosition.y * sy);

            if (_ambientGlowRect != null)
            {
                Vector2 glowPosition = new Vector2(_ambientGlowDesignPosition.x * sx, _ambientGlowDesignPosition.y * sy);
                if (_ambientGlowMotion != null)
                    _ambientGlowMotion.SetBaseAnchoredPosition(glowPosition);
                else
                    _ambientGlowRect.anchoredPosition = glowPosition;

                _ambientGlowRect.sizeDelta = _ambientGlowDesignSize * Mathf.Min(sx, sy);
            }

            if (_scanLineRect != null)
                _scanLineRect.sizeDelta = new Vector2(canvasSize.x, _scanLineDesignHeight);

            _mainBasePosition = new Vector2(_mainDesignPosition.x * sx, _mainDesignPosition.y * sy);
            if (_mainRect != null && _transition == null && !_isLoading)
                _mainRect.anchoredPosition = _mainBasePosition;

            if (_commandLabelRect != null)
            {
                _commandLabelRect.anchoredPosition = new Vector2(
                    _commandLabelDesignPosition.x * sx,
                    _mainBasePosition.y + _mainDesignHeight + _commandLabelGapAbovePanel);
            }
        }

        private static RectTransform FindChildRect(Transform root, string childName)
        {
            if (root == null) return null;
            return root.Find(childName) as RectTransform;
        }

        // ---------------------------------------------------------------
        // Button handlers
        // ---------------------------------------------------------------

        private void SetupCheckpointUI()
        {
            if (mainMenuPanel == null || !GameProgress.HasCheckpoint) return;

            Transform play = mainMenuPanel.transform.Find("PlayButton");
            if (play == null) return;

            var playLabel = play.Find("Label") != null ? play.Find("Label").GetComponent<TMP_Text>() : null;
            if (playLabel != null)
            {
                playLabel.text = GameProgress.IsCompleted ? "PLAY AGAIN" :
                    "CONTINUE // MAP " + (GameProgress.GetSavedMap() + 1).ToString();
            }

            // Clone the existing styled button so NEW GAME matches the menu's visual design.
            GameObject newGame = Instantiate(play.gameObject, play.parent);
            newGame.name = "NewGameButton";
            var newButton = newGame.GetComponent<Button>();
            if (newButton != null)
            {
                newButton.onClick.RemoveAllListeners();
                newButton.onClick.AddListener(NewGame);
            }

            var newLabel = newGame.transform.Find("Label") != null
                ? newGame.transform.Find("Label").GetComponent<TMP_Text>() : null;
            if (newLabel != null) newLabel.text = "NEW GAME";
            var newIndex = newGame.transform.Find("Index") != null
                ? newGame.transform.Find("Index").GetComponent<TMP_Text>() : null;
            if (newIndex != null) newIndex.text = "02";

            var newRect = newGame.transform as RectTransform;
            if (newRect != null) newRect.anchoredPosition = new Vector2(0f, -62f);

            string[] shifted = { "SettingsButton", "CreditsButton", "QuitButton" };
            for (int i = 0; i < shifted.Length; i++)
            {
                Transform item = mainMenuPanel.transform.Find(shifted[i]);
                if (item == null) continue;
                var rect = item as RectTransform;
                // Buttons are top-anchored inside the panel, so insert NEW GAME by moving
                // the existing ones down (negative Y) rather than up.
                if (rect != null) rect.anchoredPosition += new Vector2(0f, -62f);
                var index = item.Find("Index") != null ? item.Find("Index").GetComponent<TMP_Text>() : null;
                if (index != null) index.text = (i + 3).ToString("00");
            }

            var panelRect = mainMenuPanel.transform as RectTransform;
            if (panelRect != null) panelRect.sizeDelta += new Vector2(0f, 62f);
            _mainDesignHeight = panelRect != null ? panelRect.sizeDelta.y : _mainDesignHeight;
        }

        public void PlayGame()
        {
            GameAudio.PlayUiClick();
            if (GameProgress.IsCompleted) GameProgress.Clear();
            StartGameplay();
        }

        public void NewGame()
        {
            GameAudio.PlayUiClick();
            GameProgress.Clear();
            StartGameplay();
        }

        private void StartGameplay()
        {
            if (_isLoading) return;

            if (string.IsNullOrWhiteSpace(gameplaySceneName))
            {
                Debug.LogError("Gameplay scene name is not set.");
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
            {
                Debug.LogError("Scene '" + gameplaySceneName + "' is not in the build settings.");
                return;
            }

            _isLoading = true;
            StopTransition();
            StartCoroutine(LoadGameplayScene());
        }

        private IEnumerator LoadGameplayScene()
        {
            Time.timeScale = 1f;

            if (mainMenuPanel != null && mainMenuPanel.activeSelf)
            {
                CanvasGroup group = GetGroup(mainMenuPanel);
                if (group != null)
                {
                    group.blocksRaycasts = false;
                    group.interactable = false;
                    yield return FadeGroup(group, group.alpha, 0f, panelFadeOutDuration);
                }
            }

            SceneManager.LoadScene(gameplaySceneName);
        }

        public void OpenSettings() { SwitchPanel(settingsPanel); }
        public void OpenCredits() { SwitchPanel(creditsPanel); }
        public void ShowMainMenu() { SwitchPanel(mainMenuPanel); }

        public void QuitGame()
        {
            Application.Quit();
        }

        // ---------------------------------------------------------------
        // Panel switching
        // ---------------------------------------------------------------

        private void SwitchPanel(GameObject target)
        {
            if (target == null || _isLoading) return;

            StopTransition();

            if (_currentPanel == target && target.activeSelf)
            {
                CanvasGroup group = GetGroup(target);
                if (group != null)
                {
                    group.alpha = 1f;
                    group.blocksRaycasts = true;
                    group.interactable = true;
                }
                return;
            }

            _transition = StartCoroutine(TransitionTo(target));
        }

        private IEnumerator TransitionTo(GameObject target)
        {
            GameObject from = _currentPanel;
            HidePanelsExcept(from, target);

            CanvasGroup targetGroup = GetGroup(target);
            RectTransform targetRect = target.transform as RectTransform;
            Vector2 targetBase = GetBasePosition(target);

            if (from != null && from != target && from.activeSelf)
            {
                CanvasGroup fromGroup = GetGroup(from);
                if (fromGroup != null)
                {
                    fromGroup.blocksRaycasts = false;
                    fromGroup.interactable = false;
                }

                yield return FadeGroup(fromGroup, fromGroup != null ? fromGroup.alpha : 0f, 0f, panelFadeOutDuration);

                from.SetActive(false);
                if (fromGroup != null)
                {
                    fromGroup.alpha = 1f;
                    fromGroup.blocksRaycasts = true;
                    fromGroup.interactable = true;
                }
            }

            target.SetActive(true);

            if (targetGroup != null)
            {
                targetGroup.alpha = 0f;
                targetGroup.blocksRaycasts = false;
                targetGroup.interactable = false;
            }

            if (targetRect != null)
            {
                targetRect.localScale = Vector3.one * panelStartScale;
                targetRect.anchoredPosition = targetBase + new Vector2(0f, -panelSlideOffset);
            }

            if (panelFadeInDuration > 0f)
            {
                float elapsed = 0f;
                while (elapsed < panelFadeInDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / panelFadeInDuration);
                    float eased = 1f - Mathf.Pow(1f - t, 3f); // ease-out cubic

                    if (targetGroup != null)
                        targetGroup.alpha = eased;

                    if (targetRect != null)
                    {
                        targetRect.localScale = Vector3.one * Mathf.Lerp(panelStartScale, 1f, eased);
                        targetRect.anchoredPosition = Vector2.Lerp(
                            targetBase + new Vector2(0f, -panelSlideOffset),
                            targetBase,
                            eased);
                    }

                    yield return null;
                }
            }

            if (targetGroup != null)
            {
                targetGroup.alpha = 1f;
                targetGroup.blocksRaycasts = true;
                targetGroup.interactable = true;
            }

            if (targetRect != null)
            {
                targetRect.localScale = Vector3.one;
                targetRect.anchoredPosition = targetBase;
            }

            _currentPanel = target;
            _transition = null;
            ApplyResponsiveLayout(GetCanvasSize());
            SelectFirst(target);
        }

        private void StopTransition()
        {
            if (_transition == null) return;

            StopCoroutine(_transition);
            _transition = null;
        }

        private void HidePanelsExcept(GameObject keepA, GameObject keepB)
        {
            if (mainMenuPanel != null && mainMenuPanel != keepA && mainMenuPanel != keepB)
                mainMenuPanel.SetActive(false);
            if (settingsPanel != null && settingsPanel != keepA && settingsPanel != keepB)
                settingsPanel.SetActive(false);
            if (creditsPanel != null && creditsPanel != keepA && creditsPanel != keepB)
                creditsPanel.SetActive(false);
        }

        private void SelectFirst(GameObject panel)
        {
            // Clear selection on panel switches too; nothing should glow until the player picks a button.
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private CanvasGroup GetGroup(GameObject panel)
        {
            if (panel == null) return null;
            if (panel == mainMenuPanel) return _mainGroup;
            if (panel == settingsPanel) return _settingsGroup;
            if (panel == creditsPanel) return _creditsGroup;
            return panel.GetComponent<CanvasGroup>();
        }

        private Vector2 GetBasePosition(GameObject panel)
        {
            if (panel == mainMenuPanel) return _mainBasePosition;
            if (panel == settingsPanel) return _settingsBasePosition;
            if (panel == creditsPanel) return _creditsBasePosition;

            RectTransform rect = panel != null ? panel.transform as RectTransform : null;
            return rect != null ? rect.anchoredPosition : Vector2.zero;
        }

        private static CanvasGroup EnsureGroup(GameObject panel)
        {
            if (panel == null) return null;

            CanvasGroup group = panel.GetComponent<CanvasGroup>();
            if (group == null)
                group = panel.AddComponent<CanvasGroup>();
            return group;
        }

        private static void PreparePanel(GameObject panel, CanvasGroup group, bool visible)
        {
            if (panel == null) return;

            panel.SetActive(visible);
            if (group != null)
            {
                group.alpha = visible ? 1f : 0f;
                group.interactable = true;
                group.blocksRaycasts = true;
            }
        }

        private static void ResetRect(RectTransform rect, Vector2 position)
        {
            if (rect == null) return;

            rect.localScale = Vector3.one;
            rect.anchoredPosition = position;
        }

        private static IEnumerator FadeGroup(CanvasGroup group, float from, float to, float duration)
        {
            if (group == null) yield break;

            if (duration <= 0f)
            {
                group.alpha = to;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                group.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            group.alpha = to;
        }
    }
}
