using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class customizableElement : MonoBehaviour
{
    [SerializeField]
    public CustomizationType _type;

    [SerializeField]
    private SpriteRenderer _spriteRenderer;

    [SerializeField]
    public List<positionedSprite> _spriteOptions;

    [field: SerializeField]
    public int spriteIndex { get; set; }

    public IngredientManager ingredientManager;

    private Ingredient currentIngredient;

    public event System.Action<customizableElement> OnSpriteChanged;

    void Start()
    {
        spriteIndex = 0;
        updateSprite();
        OnSpriteChanged?.Invoke(this);
    }
    
    [ContextMenu("Next Sprite")]
    public positionedSprite nextSpriteOption()
    {
        spriteIndex = (spriteIndex + 1) % _spriteOptions.Count; //update hinh khi bam next
        updateSprite();
        OnSpriteChanged?.Invoke(this);
        return _spriteOptions[spriteIndex];
    }

    [ContextMenu("Previous Sprite")]
    public positionedSprite previousSpriteOption()
    {
        spriteIndex = (spriteIndex - 1 + _spriteOptions.Count) % _spriteOptions.Count; //update hinh khi bam previous
        updateSprite();
        OnSpriteChanged?.Invoke(this);
        return _spriteOptions[spriteIndex];
    }

    [ContextMenu("Randomize Sprite")]
    public void RandomizeSprite()
    {
        spriteIndex = Random.Range(1, _spriteOptions.Count - 1);
        updateSprite();
        OnSpriteChanged?.Invoke(this);
    }

        [ContextMenu("Randomize Sprite")]
        
    public void ResetIndex()
    {
        spriteIndex = 0;
        updateSprite();
        OnSpriteChanged?.Invoke(this);
    }

   [ContextMenu("Update Position Modifier")]
    public void UpdatePositionModifier()
    {
        if (_spriteOptions != null && _spriteOptions.Count > 0)
        {
            _spriteOptions[spriteIndex].positionModifier = _spriteRenderer.transform.localPosition;
        }
    }

    public CustomizationData GetCustomizationData()
    {
        return new CustomizationData(_type, _spriteOptions[spriteIndex]);
    }

    private void updateSprite()
    {
        if (_spriteOptions != null && _spriteOptions.Count > 0)
        {
            _spriteRenderer.sprite = _spriteOptions[spriteIndex].Sprite;
            _spriteRenderer.transform.localPosition = _spriteOptions[spriteIndex].positionModifier;

            currentIngredient = ingredientManager.GetIngredientInfo(_spriteOptions[spriteIndex].Sprite.name);
        }
    }

    public Ingredient GetCurrentIngredient()
    {
        return currentIngredient;
    }
    
}
