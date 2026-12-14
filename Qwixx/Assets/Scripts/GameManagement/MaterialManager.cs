using Unity.Netcode;
using UnityEngine;

public class MaterialManager : NetworkBehaviour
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

    private void SetColorPalette(ColorPalette colorPalette)
    {
        SetColorClient(DiceColor.Default, colorPalette.ColorDefault);
        SetColorClient(DiceColor.Color0, colorPalette.Color0);
        SetColorClient(DiceColor.Color1, colorPalette.Color1);
        SetColorClient(DiceColor.Color2, colorPalette.Color2);
        SetColorClient(DiceColor.Color3, colorPalette.Color3);
        SetColorClient(DiceColor.Color4, colorPalette.Color4);
    }

    private void SetColorClient(DiceColor color, Color newColor)
    {
        if (_materialCollection.MaterialDictionary.ContainsKey(color))
        {
            _materialCollection.MaterialDictionary[color].color = newColor;
        }
        if (_materialCollection.UiMaterialDictionary.ContainsKey(color))
        {
            _materialCollection.UiMaterialDictionary[color].color = newColor;
        }
    }

    public void SetColorPaletteOnline(ColorPalette colorPalette)
    {
        if(DidColorChange(DiceColor.Default, colorPalette.ColorDefault))
        {
            SetColorClientRpc(DiceColor.Default, colorPalette.ColorDefault);
        }

        if (DidColorChange(DiceColor.Color0, colorPalette.Color0))
        {
            SetColorClientRpc(DiceColor.Color0, colorPalette.Color0);
        }

        if (DidColorChange(DiceColor.Color1, colorPalette.Color1))
        {
            SetColorClientRpc(DiceColor.Color1, colorPalette.Color1);
        }

        if (DidColorChange(DiceColor.Color2, colorPalette.Color2))
        {
            SetColorClientRpc(DiceColor.Color2, colorPalette.Color2);
        }

        if (DidColorChange(DiceColor.Color3, colorPalette.Color3))
        {
            SetColorClientRpc(DiceColor.Color3, colorPalette.Color3);
        }

        if (DidColorChange(DiceColor.Color4, colorPalette.Color4))
        {
            SetColorClientRpc(DiceColor.Color4, colorPalette.Color4);
        }
    }

    private bool DidColorChange(DiceColor color, Color newColor)
    {
        if (_materialCollection.MaterialDictionary.ContainsKey(color))
        {
            return _materialCollection.MaterialDictionary[color].color != newColor;
        }

        return false;
    }



    [Rpc(SendTo.ClientsAndHost)]
    private void SetColorClientRpc(DiceColor color, Color newColor)
    {
        if (_materialCollection.MaterialDictionary.ContainsKey(color))
        {
            _materialCollection.MaterialDictionary[color].color = newColor;
        }
        if (_materialCollection.UiMaterialDictionary.ContainsKey(color))
        {
            _materialCollection.UiMaterialDictionary[color].color = newColor;
        }
    }

    public Material GetMaterial(DiceColor color)
    {
        if (_materialCollection.MaterialDictionary.ContainsKey(color))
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
