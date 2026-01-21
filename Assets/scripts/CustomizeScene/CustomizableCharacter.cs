using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomizableCharacter : MonoBehaviour
{
    [SerializeField]
    private CustomizedCharacter _character;
    [SerializeField]
    private SandwichData _sandwichData;

    public PlayerColliderData colliderData;

    [ContextMenu("Randomize All Customizables")]
    public void RandomizeAllCustomizables()
    {
        customizableElement[] elements = GetComponentsInChildren<customizableElement>();
        foreach (var element in elements)
        {
            element.RandomizeSprite();
        }
        AudioManager.Instance.PlaySFX(AudioManager.Instance.click);
    }

    [ContextMenu("Reser Setup")]
        public void Reset()
    {
        customizableElement[] elements = GetComponentsInChildren<customizableElement>();
        foreach (var element in elements)
        {
            element.ResetIndex();
        }
        AudioManager.Instance.PlaySFX(AudioManager.Instance.click);
    }

    public void StoreCustomizationData()
    {
        var elements = GetComponentsInChildren<customizableElement>();
        _character.Datas.Clear();
        _sandwichData.Clear();

        foreach (var element in elements)
        {
           _character.Datas.Add(element.GetCustomizationData());

           var ingredient = element.GetCurrentIngredient();
           if (ingredient == null) continue;
                _sandwichData.sweet += ingredient.sweet;
                _sandwichData.salty += ingredient.salty;
                _sandwichData.sour += ingredient.sour;
                _sandwichData.bitter += ingredient.bitter;
                _sandwichData.umami += ingredient.umami;
        }

        OnDone();
        SceneManager.LoadScene("PlayScene");
        AudioManager.Instance.PlaySFX(AudioManager.Instance.click);
    }

    public void OnDone()
    {
        string scene = SceneManager.GetActiveScene().name;

        if (scene.StartsWith("1F")) colliderData.floorIndex = 1;
        else if (scene.StartsWith("2F")) colliderData.floorIndex = 2;
        else if (scene.StartsWith("3F")) colliderData.floorIndex = 3;

        colliderData.colliderHeightMultiplier = colliderData.floorIndex;

    }
}
