using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ColorPaletteCustomPreset : ColorPalettePresetBase
{
    [SerializeField]
    private GameObject _colorImagePrefab = null;

    [SerializeField]
    private Button _selectButton = null;

    private ColorPickerUI _colorPicker = null;

    private Dictionary<DiceColor, ColorPaletteCustomPresetImage> _colorImages = new Dictionary<DiceColor, ColorPaletteCustomPresetImage>();

    private bool _isSelected = false;

    private new void Start()
    {
        base.Start();

        if (_colorImagePrefab == null)
        {
            Debug.LogError("No color image prefab was asigned");
        }

        if(_selectButton == null)
        {
            Debug.LogError("No select button was asigned");
        }

        _colorPalette = ScriptableObject.CreateInstance<ColorPalette>();
    }

    private void OnEnable()
    {
        _selectButton.onClick.AddListener(SelectButtonClicked);
    }

    private void OnDisable()
    {
        _selectButton.onClick.RemoveListener(SelectButtonClicked);
    }

    public void SetColorPicker(ColorPickerUI colorPicker)
    {
        _colorPicker = colorPicker;

        SetupColorPalette();
    }

    private void SetupColorPalette()
    {
        CreateColor(DiceColor.Default);
        CreateColor(DiceColor.Color4);
        CreateColor(DiceColor.Color3);
        CreateColor(DiceColor.Color2);
        CreateColor(DiceColor.Color1);
        CreateColor(DiceColor.Color0);
    }

    private void CreateColor(DiceColor diceColor)
    {
        GameObject colorImage = Instantiate(_colorImagePrefab, transform);
        _colorImages[diceColor] = colorImage.GetComponent<ColorPaletteCustomPresetImage>();
        if (_colorImages[diceColor] == null)
        {
            Debug.LogError("No ColorPaletteCustomPresetImage script was found on the prefab");
            return;
        }
        _colorImages[diceColor].DiceColor = diceColor;
        _colorImages[diceColor].SetColor(MaterialManager.Instance.GetMaterial(diceColor).color);
        _colorImages[diceColor].SetColorPicker(_colorPicker);
        _colorImages[diceColor].ColorChangedEvent.AddListener(ColorChangedEvent);
        _colorImages[diceColor].SetParent(this);
    }

    protected override void Enable()
    {
        _isSelected = true;
    }

    protected override ColorPalette GetColorPalette()
    {
        foreach(var colorImage in _colorImages)
        {
            SetColor(colorImage.Key, colorImage.Value.GetColor());
        }

        return _colorPalette;
    }

    private void ColorChangedEvent(DiceColor diceColor, Color color)
    {
        SetColor(diceColor, color);
        if(_isSelected)
        {
            MaterialManager.Instance.SetColorPaletteOnline(_colorPalette);
        }
    }

    protected override void Disable()
    {
        _isSelected = false;
        _colorPicker.Deactivate();
    }

    private void SetColor(DiceColor diceColor, Color color)
    {
        switch(diceColor)
        {
            case DiceColor.Default:
                _colorPalette.ColorDefault = color;
                break;
            case DiceColor.Color4:
                _colorPalette.Color4 = color;
                break;
            case DiceColor.Color3:
                _colorPalette.Color3 = color;
                break;
            case DiceColor.Color2:
                _colorPalette.Color2 = color;
                break;
            case DiceColor.Color1:
                _colorPalette.Color1 = color;
                break;
            case DiceColor.Color0:
                _colorPalette.Color0 = color;
                break;
        }
    }
}
