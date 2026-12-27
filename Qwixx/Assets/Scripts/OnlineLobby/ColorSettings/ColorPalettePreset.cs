using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ColorPalettePreset : ColorPalettePresetBase
{
    [SerializeField]
    private GameObject _colorImagePrefab = null;

    [SerializeField]
    private Button _selectButton = null;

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

        _selectButton.onClick.AddListener(SelectButtonClicked);
    }

    public void SetColorPalette(ColorPalette palette)
    {
        _colorPalette = palette;
        CreateColor(palette.ColorDefault);
        CreateColor(palette.Color4);
        CreateColor(palette.Color3);
        CreateColor(palette.Color2);
        CreateColor(palette.Color1);
        CreateColor(palette.Color0);
    }

    private void CreateColor(Color color)
    {
        GameObject colorImage = Instantiate(_colorImagePrefab, transform);
        ColorPalettePresetImage colorImageScript = colorImage.GetComponent<ColorPalettePresetImage>();
        if (colorImageScript == null)
        {
            Debug.LogError("No ColorPalettePresetImage script was found on the prefab");
            return;
        }
        colorImageScript.SetColor(color);
    }

    
}
