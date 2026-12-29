using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ColorPaletteCustomPresetImage : MonoBehaviour
{
    [SerializeField]
    private Image _image = null;

    [SerializeField]
    private Button _editButton = null;

    private ColorPickerUI _colorPicker = null;

    private DiceColor _diceColor = DiceColor.Default;
    public DiceColor DiceColor
    {
        get
        {
            return _diceColor;
        }

        set
        {
            _diceColor = value;
        }
    }

    private bool _isSelected = false;
    public bool IsSelected
    {
        set
        {
            _isSelected = value;
        }
    }

    public UnityEvent<DiceColor, Color> ColorChangedEvent = new();

    private ColorPalettePresetBase _parent = null;

    public void SetParent(ColorPalettePresetBase parent)
    {
        _parent = parent;
    }

    private void Start()
    {
        if (_image == null)
        {
            Debug.LogError("No image was asigned");
        }

        if(_editButton == null)
        {
            Debug.LogError("No edit button was asigned");
        }

    }

    private void OnEnable()
    {
        _editButton.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _editButton.onClick.RemoveListener(OnClick);
    }

    public void SetColor(Color color)
    {
        _image.color = color;
        ColorChangedEvent.Invoke(_diceColor, color);
    }

    public Color GetColor()
    {
        return _image.color;
    }

    public void SetColorPicker(ColorPickerUI colorPicker)
    {
        _colorPicker = colorPicker;
    }

    private void OnClick()
    {
        if (_colorPicker == null)
        {
            Debug.LogError("No color picker was asigned");
            return;
        }
        _colorPicker.Activate(_image.color);

        _colorPicker.ColorChangedEvent.AddListener(OnColorChanged);

        _parent.SelectButtonClicked();
    }

    private void OnColorChanged(Color newColor)
    {
        SetColor(newColor);
    }
}
