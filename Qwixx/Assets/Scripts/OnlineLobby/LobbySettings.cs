using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LobbySettings : MonoBehaviour
{
    [SerializeField]
    private GameObject _settingsContainer = null;

    [SerializeField]
    private GameObject _colorPicker = null;

    [Header("Button")]
    [SerializeField]
    private Button _settingsButton = null;

    [SerializeField]
    private Image _settingsButtonImage = null;

    [SerializeField]
    private Sprite _openSettingsSprite = null;

    [SerializeField]
    private Sprite _closeSettingsSprite = null;


    private void Start()
    {
        if(_settingsContainer == null)
        {
            Debug.LogError("No settings container was asigned");
        }

        if(_colorPicker == null)
        {
            Debug.LogError("No color picker was asigned");
        }

        if (_settingsButton == null)
        {
            Debug.LogError("No settings button was asigned");
        }

        if(_settingsButtonImage == null)
        {
            Debug.LogError("No settings button image was asigned");
        }

        if (_openSettingsSprite == null)
        {
            Debug.LogError("No open settings sprite was asigned");
        }

        if(_closeSettingsSprite == null)
        {
            Debug.LogError("No close settings sprite was asigned");
        }

        CloseSettings();
    }

    private void OnEnable()
    {
        _settingsButton.onClick.AddListener(SettingsButtonClicked);
    }

    private void OnDisable()
    {
        _settingsButton.onClick.RemoveListener(SettingsButtonClicked);
    }



    private void SettingsButtonClicked()
    {
        SetSettings(!_settingsContainer.activeInHierarchy);
    }

    private void SetSettings(bool active)
    {
        _settingsContainer.SetActive(active);
        _settingsButtonImage.sprite = active ? _closeSettingsSprite : _openSettingsSprite;
        _colorPicker.SetActive(false);
    }

    private void CloseSettings()
    {
       SetSettings(false);
    }
}
