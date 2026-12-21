using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeepSignal.Menu
{
    [RequireComponent(typeof(Selectable))]
    public class MenuButtonVisual : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler,
        ISelectHandler, IDeselectHandler
    {
        [Header("Targets")]
        [SerializeField] private Graphic background;
        [SerializeField] private Graphic label;
        [SerializeField] private CanvasGroup glowGroup;

        [Header("Interaction")]
        [SerializeField] private bool selectOnPointerEnter = true;
        [SerializeField] private bool wrapNavigationAround = true;

        [Header("Colors")]
        [SerializeField] private Color normalBackground = new Color(0.09f, 0.15f, 0.2f, 0.85f);
        [SerializeField] private Color hoverBackground = new Color(0.13f, 0.35f, 0.48f, 0.95f);
        [SerializeField] private Color pressedBackground = new Color(0.08f, 0.52f, 0.68f, 1f);
        [SerializeField] private Color normalLabel = new Color(0.78f, 0.92f, 1f, 1f);
        [SerializeField] private Color hoverLabel = new Color(1f, 1f, 1f, 1f);

        [Header("Glow")]
        [SerializeField] private float glowNormalAlpha;
        [SerializeField] private float glowHoverAlpha = 0.6f;
        [SerializeField] private float glowScaleNormal = 1f;
        [SerializeField] private float glowScaleHover = 1.08f;
        [SerializeField] private float glowPulseAmount = 0.06f;
        [SerializeField] private float glowPulseSpeed = 3.5f;

        [Header("Animation")]
        [SerializeField] private float scaleNormal = 1f;
        [SerializeField] private float scaleHover = 1.04f;
        [SerializeField] private float scalePressed = 0.98f;
        [SerializeField] private float lerpSpeed = 16f;

        private bool _pointerHovered;
        private bool _selected;
        private bool _pressed;
        private Selectable _selectable;
        private Vector3 _targetScale;
        private Color _targetBackground;
        private Color _targetLabel;
        private float _targetGlowAlpha;
        private float _targetGlowScale;
        private Vector3 _glowBaseScale = Vector3.one;
        private bool _dirty;

        private bool IsHighlighted => _pointerHovered || _selected;

        private void Awake()
        {
            if (background == null) background = GetComponent<Graphic>();
            _selectable = GetComponent<Selectable>();

            if (glowGroup != null)
                _glowBaseScale = glowGroup.transform.localScale;

            _targetScale = Vector3.one * scaleNormal;
            _targetBackground = normalBackground;
            _targetLabel = normalLabel;
            _targetGlowAlpha = glowNormalAlpha;
            _targetGlowScale = glowScaleNormal;
            ApplyInstant();
        }

        private void OnEnable()
        {
            _pointerHovered = false;
            _pressed = false;
            _selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
            EnsureWrapNavigation();
            UpdateTarget();
            ApplyInstant();
        }

        private void Update()
        {
            bool pulsing = IsHighlighted && glowGroup != null && glowPulseAmount > 0.0001f;
            if (!_dirty && !pulsing) return;

            float k = 1f - Mathf.Exp(-lerpSpeed * Time.unscaledDeltaTime);

            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, k);

            if (background != null)
                background.color = Color.Lerp(background.color, _targetBackground, k);

            if (label != null)
                label.color = Color.Lerp(label.color, _targetLabel, k);

            if (glowGroup != null)
            {
                float glowAlpha = _targetGlowAlpha;
                if (pulsing)
                    glowAlpha += Mathf.Sin(Time.unscaledTime * glowPulseSpeed) * glowPulseAmount;
                glowAlpha = Mathf.Clamp01(glowAlpha);

                glowGroup.alpha = Mathf.Lerp(glowGroup.alpha, glowAlpha, k);
                glowGroup.transform.localScale = Vector3.Lerp(
                    glowGroup.transform.localScale,
                    _glowBaseScale * _targetGlowScale,
                    k);
            }

            // 목표값에 충분히 가까워지면 즉시 스냅하고 갱신을 멈춘다
            bool scaleDone = (transform.localScale - _targetScale).sqrMagnitude < 1e-5f;
            bool backgroundDone = background == null
                || ColorDistanceSq(background.color, _targetBackground) < 1e-5f;
            bool labelDone = label == null
                || ColorDistanceSq(label.color, _targetLabel) < 1e-5f;
            bool glowDone = glowGroup == null
                || (Mathf.Abs(glowGroup.alpha - _targetGlowAlpha) < 0.002f
                    && (glowGroup.transform.localScale - _glowBaseScale * _targetGlowScale).sqrMagnitude < 1e-5f);

            if (scaleDone & backgroundDone & labelDone & glowDone && !pulsing)
            {
                ApplyInstant();
                _dirty = false;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _pointerHovered = true;
            SelectThis();
            UpdateTarget();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _pointerHovered = false;
            _pressed = false;
            UpdateTarget();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressed = true;
            SelectThis();
            UpdateTarget();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
            UpdateTarget();
        }

        public void OnSelect(BaseEventData eventData)
        {
            _selected = true;
            UpdateTarget();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _selected = false;
            _pointerHovered = false;
            _pressed = false;
            UpdateTarget();
        }

        private void SelectThis()
        {
            if (!selectOnPointerEnter || EventSystem.current == null) return;
            if (EventSystem.current.currentSelectedGameObject == gameObject) return;
            if (_selectable == null || !_selectable.IsActive() || !_selectable.IsInteractable()) return;

            EventSystem.current.SetSelectedGameObject(gameObject);
        }

        private void EnsureWrapNavigation()
        {
            if (_selectable == null || !wrapNavigationAround) return;

            Navigation navigation = _selectable.navigation;
            if (navigation.mode != Navigation.Mode.None && !navigation.wrapAround)
            {
                navigation.wrapAround = true;
                _selectable.navigation = navigation;
            }
        }

        private void UpdateTarget()
        {
            if (_pressed)
            {
                _targetScale = Vector3.one * scalePressed;
                _targetBackground = pressedBackground;
                _targetLabel = hoverLabel;
                _targetGlowAlpha = glowHoverAlpha;
                _targetGlowScale = glowScaleHover;
            }
            else if (IsHighlighted)
            {
                _targetScale = Vector3.one * scaleHover;
                _targetBackground = hoverBackground;
                _targetLabel = hoverLabel;
                _targetGlowAlpha = glowHoverAlpha;
                _targetGlowScale = glowScaleHover;
            }
            else
            {
                _targetScale = Vector3.one * scaleNormal;
                _targetBackground = normalBackground;
                _targetLabel = normalLabel;
                _targetGlowAlpha = glowNormalAlpha;
                _targetGlowScale = glowScaleNormal;
            }

            _dirty = true;
        }

        private void ApplyInstant()
        {
            transform.localScale = _targetScale;

            if (background != null) background.color = _targetBackground;
            if (label != null) label.color = _targetLabel;

            if (glowGroup != null)
            {
                glowGroup.alpha = _targetGlowAlpha;
                glowGroup.transform.localScale = _glowBaseScale * _targetGlowScale;
            }
        }

        private static float ColorDistanceSq(Color a, Color b)
        {
            float dr = a.r - b.r;
            float dg = a.g - b.g;
            float db = a.b - b.b;
            float da = a.a - b.a;
            return dr * dr + dg * dg + db * db + da * da;
        }
    }
}
