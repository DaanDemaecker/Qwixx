using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ColorSettings : MonoBehaviour
{
    [SerializeField]
    private List<ColorPalette> _colorPalettes = new();

    [SerializeField]
    private GameObject _colorPresetPrefab = null;

    [SerializeField]
    private GameObject _customPresetPrefab = null;

    [SerializeField]
    private GameObject _colorPresetsParent = null;

    [SerializeField]
    private UiGridScaler _gridScaler = null;

    [SerializeField]
    private ColorPickerUI _colorPickerUI = null;

    private void Start()
    {
        if (_colorPresetPrefab == null)
        {
            Debug.LogError("No color preset prefab was asigned");
        }
        if (_colorPalettes.Count == 0)
        {
            Debug.LogError("No color palettes were asigned");
        }

        if(_colorPresetsParent == null)
        {
            Debug.LogError("No color presets parent was asigned");
        }

        if(_gridScaler == null)
        {
            Debug.LogError("No grid scaler was asigned");
        }


        SetupColorPresets();
    }


    private async Task SetupColorPresets()
    {
        List<ColorPalettePreset> presetObjectList = new();

        foreach (var palette in _colorPalettes)
        {
            var preset = Instantiate(_colorPresetPrefab, _colorPresetsParent.transform);
            var presetScript = preset.GetComponent<ColorPalettePreset>();
            if (presetScript == null)
            {
                Debug.LogError("Color preset prefab has no ColorPalettePreset script attached");
                return;
            }
            presetScript.SetColorPalette(palette);

            presetObjectList.Add(presetScript);

            _gridScaler.RowAmount = _colorPresetsParent.transform.childCount;
        }

        if(_customPresetPrefab != null)
        {
            var customPreset = Instantiate(_customPresetPrefab, _colorPresetsParent.transform);
            _gridScaler.RowAmount = _colorPresetsParent.transform.childCount;

            if(customPreset.TryGetComponent<ColorPaletteCustomPreset>(out var customPresetScript))
            {
                customPresetScript.SetColorPicker(_colorPickerUI);

                foreach (ColorPalettePreset preset in presetObjectList)
                {
                    preset.SelectedEvent.AddListener(customPresetScript.Disable);
                }

            }
            else
            {
                Debug.LogError("Custom preset prefab has no ColorPaletteCustomPreset script attached");
            }
        }
    }
}
