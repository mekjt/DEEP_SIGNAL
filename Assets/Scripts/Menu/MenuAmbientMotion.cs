using UnityEngine;

namespace DeepSignal.Menu
{
    public class MenuAmbientMotion : MonoBehaviour
    {
        [Header("Position Drift")]
        [SerializeField] private Vector2 driftAmplitude = new Vector2(12f, 8f);
        [SerializeField] private Vector2 driftSpeed = new Vector2(0.25f, 0.18f);

        [Header("Rotation / Scale")]
        [SerializeField] private float rotationAmplitude = 6f;
        [SerializeField] private float rotationSpeed = 0.12f;
        [SerializeField] private float spinSpeed;
        [SerializeField] private float scaleAmplitude = 0.03f;
        [SerializeField] private float scaleSpeed = 0.35f;

        [Header("Alpha (optional)")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float alphaMin = 0.75f;
        [SerializeField] private float alphaMax = 1f;
        [SerializeField] private float alphaSpeed = 0.2f;

        private RectTransform _rect;
        private Vector2 _startAnchoredPos;
        private Vector3 _startScale;
        private Quaternion _startRotation;
        private float _seed;

        public Vector2 BaseAnchoredPosition => _startAnchoredPos;

        private void Awake()
        {
            _rect = transform as RectTransform;
            _startAnchoredPos = _rect != null ? _rect.anchoredPosition : (Vector2)transform.localPosition;
            _startScale = transform.localScale;
            _startRotation = transform.localRotation;
            _seed = Random.value * 10f;
        }

        public void SetBaseAnchoredPosition(Vector2 position)
        {
            _startAnchoredPos = position;
        }

        private void Update()
        {
            float t = Time.unscaledTime + _seed;

            float dx = Mathf.Sin(t * driftSpeed.x) * driftAmplitude.x;
            float dy = Mathf.Cos(t * driftSpeed.y) * driftAmplitude.y;

            if (_rect != null)
            {
                _rect.anchoredPosition = _startAnchoredPos + new Vector2(dx, dy);
            }
            else
            {
                transform.localPosition = new Vector3(
                    _startAnchoredPos.x + dx,
                    _startAnchoredPos.y + dy,
                    transform.localPosition.z);
            }

            float angle = Mathf.Sin(t * rotationSpeed) * rotationAmplitude + Mathf.Repeat(spinSpeed * t, 360f);
            transform.localRotation = _startRotation * Quaternion.Euler(0f, 0f, angle);

            float scale = 1f + Mathf.Sin(t * scaleSpeed) * scaleAmplitude;
            transform.localScale = _startScale * scale;

            if (canvasGroup != null)
            {
                float alpha = Mathf.Lerp(alphaMin, alphaMax, (Mathf.Sin(t * alphaSpeed) + 1f) * 0.5f);
                canvasGroup.alpha = alpha;
            }
        }
    }
}
