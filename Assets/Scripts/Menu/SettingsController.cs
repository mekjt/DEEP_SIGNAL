using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeepSignal.Menu
{
    public class SettingsController : MonoBehaviour
    {
        private const string VolumePrefKey = "deepsignal.volume";
        private const string ResolutionPrefKey = "deepsignal.resolution";
        private const string FullscreenPrefKey = "deepsignal.fullscreen";

        [Header("UI")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private TMP_Text volumeValueLabel;

        private readonly List<Resolution> _resolutionOptions = new List<Resolution>();
        private bool _isInitialized;

        private static readonly Vector2Int[] FallbackResolutions =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080),
            new Vector2Int(2560, 1440),
            new Vector2Int(3840, 2160),
        };

        private void OnEnable()
        {
            if (!_isInitialized)
            {
                BuildResolutionOptions();
                LoadSettings();
                BindEvents();
                _isInitialized = true;
                return;
            }

            BindEvents();
            RefreshUI();
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        private void BuildResolutionOptions()
        {
            if (resolutionDropdown == null) return;

            _resolutionOptions.Clear();
            resolutionDropdown.ClearOptions();

            Resolution[] resolutions = Screen.resolutions;
            List<string> labels = new List<string>();
            HashSet<string> seen = new HashSet<string>();

            // 주사율이 다른 같은 해상도는 한 번만 담는다
            for (int i = resolutions.Length - 1; i >= 0; i--)
            {
                Resolution r = resolutions[i];
                string key = r.width + "x" + r.height;
                if (!seen.Contains(key))
                {
                    seen.Add(key);
                    _resolutionOptions.Add(r);
                }
            }
            _resolutionOptions.Reverse();

            if (_resolutionOptions.Count == 0)
            {
                for (int i = 0; i < FallbackResolutions.Length; i++)
                {
                    Vector2Int f = FallbackResolutions[i];
                    _resolutionOptions.Add(new Resolution { width = f.x, height = f.y });
                }
            }

            bool foundCurrent = false;
            for (int i = 0; i < _resolutionOptions.Count; i++)
            {
                if (_resolutionOptions[i].width == Screen.width && _resolutionOptions[i].height == Screen.height)
                {
                    foundCurrent = true;
                    break;
                }
            }
            if (!foundCurrent)
            {
                _resolutionOptions.Add(Screen.currentResolution);
            }

            _resolutionOptions.Sort((a, b) =>
                a.width != b.width ? a.width.CompareTo(b.width) : a.height.CompareTo(b.height));

            for (int i = 0; i < _resolutionOptions.Count; i++)
            {
                Resolution r = _resolutionOptions[i];
                labels.Add(r.width + " x " + r.height);
            }

            resolutionDropdown.AddOptions(labels);
        }

        private void LoadSettings()
        {
            float volume = PlayerPrefs.GetFloat(VolumePrefKey, 0.8f);
            ApplyVolume(volume);

            bool fullscreen = PlayerPrefs.GetInt(FullscreenPrefKey, Screen.fullScreen ? 1 : 0) == 1;
            int savedResolution = PlayerPrefs.GetInt(ResolutionPrefKey, -1);
            int resolutionIndex = ResolveResolutionIndex(savedResolution);

            ApplyResolution(resolutionIndex, fullscreen);
            RefreshUI(volume, resolutionIndex, fullscreen);
        }

        private int ResolveResolutionIndex(int savedResolution)
        {
            if (savedResolution >= 0 && savedResolution < _resolutionOptions.Count)
                return savedResolution;

            int width = Screen.width;
            int height = Screen.height;
            for (int i = 0; i < _resolutionOptions.Count; i++)
            {
                if (_resolutionOptions[i].width == width && _resolutionOptions[i].height == height)
                    return i;
            }

            return _resolutionOptions.Count - 1;
        }

        private void BindEvents()
        {
            if (volumeSlider != null)
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            if (resolutionDropdown != null)
                resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        private void UnbindEvents()
        {
            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
            if (resolutionDropdown != null)
                resolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
        }

        private void RefreshUI()
        {
            float volume = PlayerPrefs.GetFloat(VolumePrefKey, AudioListener.volume);
            bool fullscreen = PlayerPrefs.GetInt(FullscreenPrefKey, Screen.fullScreen ? 1 : 0) == 1;
            int resolutionIndex = ResolveResolutionIndex(PlayerPrefs.GetInt(ResolutionPrefKey, -1));
            RefreshUI(volume, resolutionIndex, fullscreen);
        }

        private void RefreshUI(float volume, int resolutionIndex, bool fullscreen)
        {
            if (volumeSlider != null)
                volumeSlider.SetValueWithoutNotify(volume);
            if (resolutionDropdown != null)
                resolutionDropdown.SetValueWithoutNotify(resolutionIndex);
            if (fullscreenToggle != null)
                fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

            UpdateVolumeLabel(volume);
        }

        private void OnVolumeChanged(float value)
        {
            ApplyVolume(value);
            UpdateVolumeLabel(value);
            PlayerPrefs.SetFloat(VolumePrefKey, value);
            PlayerPrefs.Save();
        }

        private void UpdateVolumeLabel(float value)
        {
            if (volumeValueLabel != null)
            {
                volumeValueLabel.text = Mathf.RoundToInt(Mathf.Clamp01(value) * 100f).ToString() + "%";
            }
        }

        private void OnResolutionChanged(int index)
        {
            bool fullscreen = fullscreenToggle != null ? fullscreenToggle.isOn : Screen.fullScreen;
            ApplyResolution(index, fullscreen);
            PlayerPrefs.SetInt(ResolutionPrefKey, index);
            PlayerPrefs.Save();
        }

        private void OnFullscreenChanged(bool isFullscreen)
        {
            int index = resolutionDropdown != null ? resolutionDropdown.value : ResolveResolutionIndex(-1);
            ApplyResolution(index, isFullscreen);
            PlayerPrefs.SetInt(FullscreenPrefKey, isFullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }

        private static void ApplyVolume(float value)
        {
            AudioListener.volume = Mathf.Clamp01(value);
        }

        private void ApplyResolution(int index, bool fullscreen)
        {
            if (_resolutionOptions.Count == 0) return;

            index = Mathf.Clamp(index, 0, _resolutionOptions.Count - 1);
            Resolution r = _resolutionOptions[index];

            if (Screen.width == r.width && Screen.height == r.height && Screen.fullScreen == fullscreen)
                return;

            Screen.SetResolution(r.width, r.height, fullscreen);
        }
    }
}
