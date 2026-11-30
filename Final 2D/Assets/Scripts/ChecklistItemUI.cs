using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistyValley;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage, _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;
    [SerializeField] private TMP_Text _label;

    public void Show(Herb herb, bool checkedOff)
    {
        _itemImage.sprite = herb.Icon;
        _itemImage.preserveAspect = true;
        _label.text = Herb.Label(herb.Type);
        _checkImage.sprite = _filledCheckSprite;
        _checkImage.enabled = checkedOff;
    }
}
