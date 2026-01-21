using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UI_customizePicker : MonoBehaviour
{   
    [SerializeField]
    private customizableElement _customizableElement;
    [SerializeField]
    private IngredientManager _ingredientManager;

    [SerializeField]
    private Button _nextButton;

    [SerializeField]
    private Button _previousButton;

    [SerializeField]
    private TMP_Text _spriteID;

    private void Start()
    {
        _customizableElement.spriteIndex = 0;
        UpdateSpriteID();

        _nextButton.onClick.AddListener(() =>
        {
            _customizableElement.nextSpriteOption();
            UpdateSpriteID();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.click);
        });
        _previousButton.onClick.AddListener(() =>
        {
            _customizableElement.previousSpriteOption();
            UpdateSpriteID();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.click);
        });
    }
    public void UpdateSpriteID()
    {
        var currentSprite = _customizableElement._spriteOptions[_customizableElement.spriteIndex];
        _spriteID.text = currentSprite.spriteName;
    }
}