using UnityEngine;

public class MaterialManager : MonoBehaviour
{
    [SerializeField]
    private MaterialCollection _materialCollection = null;

    [SerializeField]
    private ColorPalette _colorPalette = null;


    private static MaterialManager _sInstance = null;

    public static MaterialManager Instance
    {
        get
        {
            return _sInstance;
        }
    }

    private void Awake()
    {
        if (_sInstance != null)
        {
            Debug.LogError("An instance of this singleton already exists");
        }

        _sInstance = this;

        if (_materialCollection == null)
        {
            Debug.LogError("No material collection was given");
        }

        if (_colorPalette == null)
        {
            Debug.LogError("No color palette was given");
        }

        SetColorPalette(_colorPalette);
    }

    public void SetColorPalette(ColorPalette colorPalette)
    {
        _materialCollection.MaterialDictionary[DiceColor.Default].color = colorPalette.ColorDefault;
        _materialCollection.UiMaterialDictionary[DiceColor.Default].color = colorPalette.ColorDefault;

        _materialCollection.MaterialDictionary[DiceColor.Color0].color = colorPalette.Color0;
        _materialCollection.UiMaterialDictionary[DiceColor.Color0].color = colorPalette.Color0;

        _materialCollection.MaterialDictionary[DiceColor.Color1].color = colorPalette.Color1;
        _materialCollection.UiMaterialDictionary[DiceColor.Color1].color = colorPalette.Color1;

        _materialCollection.MaterialDictionary[DiceColor.Color2].color = colorPalette.Color2;
        _materialCollection.UiMaterialDictionary[DiceColor.Color2].color = colorPalette.Color2;

        _materialCollection.MaterialDictionary[DiceColor.Color3].color = colorPalette.Color3;
        _materialCollection.UiMaterialDictionary[DiceColor.Color3].color = colorPalette.Color3;

        _materialCollection.MaterialDictionary[DiceColor.Color4].color = colorPalette.Color4;
        _materialCollection.UiMaterialDictionary[DiceColor.Color4].color = colorPalette.Color4;
    }

    public Material GetMaterial(DiceColor color)
    {
        if(_materialCollection.MaterialDictionary.ContainsKey(color))
        {
            return _materialCollection.MaterialDictionary[color];
        }

        return default;
    }

    public Material GetUiMaterial(DiceColor color)
    {
        if (_materialCollection.UiMaterialDictionary.ContainsKey(color))
        {
            return _materialCollection.UiMaterialDictionary[color];
        }

        return default;
    }
}
