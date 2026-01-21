using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CustomizedCharacterElement : MonoBehaviour
{
    [field: SerializeField]
    public CustomizationType Type { get; private set; }

    [SerializeField]
    private CustomizedCharacter _character;

    private SpriteRenderer _spriteRenderer;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        var customization = _character.Datas.FirstOrDefault(d => d.Type == Type);
        
        if (customization != null)
        {
            _spriteRenderer.sprite = customization.Sprite.Sprite;
            transform.localPosition = customization.Sprite.positionModifier;
        }
        else
        {
            Debug.LogWarning($"No customization data found for type {Type}");
            _spriteRenderer.sprite = null;
        }
    }
}
