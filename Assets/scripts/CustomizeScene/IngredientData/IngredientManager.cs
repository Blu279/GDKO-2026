using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class IngredientManager : MonoBehaviour
{
    public static IngredientManager Instance { get; private set; }

    private Dictionary<string, Ingredient> ingredientDictionary = new Dictionary<string, Ingredient>();
    private List<Ingredient> selectedIngredients = new List<Ingredient>();
    
    public SandwichBuilder sandwichBuilder;
    public customizableElement[] customizableElements;
    int sweet, salty, sour, bitter, umami;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        

        foreach (var element in customizableElements)
        {
            element.OnSpriteChanged += OnIngredientChanged;
        }

        RecalculateTotalFlavors();
        LoadIngredients();

        AudioManager.Instance.PlayBGM(AudioManager.Instance.menuBgm);
    }

    void OnIngredientChanged(customizableElement element)
    {
        RecalculateTotalFlavors();
    }

    void RecalculateTotalFlavors()
    {
        Debug.Log("RecalculateTotalFlavors");

        sweet = salty = sour = bitter = umami = 0;

        foreach (var element in customizableElements)
        {
            var ingredient = element.GetCurrentIngredient();
            if (ingredient == null) continue;
            {
                Debug.Log($"Element: {element.name}, ingredient = {element.GetCurrentIngredient()}");
                sweet += ingredient.sweet;
                salty += ingredient.salty;
                sour += ingredient.sour;
                bitter += ingredient.bitter;
                umami += ingredient.umami;
            }
        }

        Debug.Log($"TOTAL: {sweet},{salty},{sour},{bitter},{umami}");
        sandwichBuilder.UpdateUI(sweet, salty, sour, bitter, umami);
    }

    private void LoadIngredients()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("Ingredients");
        
        if (jsonFile != null)
        {
            // File JSON có cấu trúc mảng 2 chiều, cần parse đặc biệt
            string jsonString = "{\"ingredients\":" + jsonFile.text.Trim('[', ']') + "}";
            IngredientListWrapper wrapper = JsonUtility.FromJson<IngredientListWrapper>(jsonString);
            
            foreach (var ingredient in wrapper.ingredients)
            {
                ingredientDictionary[ingredient.spriteID] = ingredient;
            }
            
            Debug.Log($"Đã load {ingredientDictionary.Count} nguyên liệu");
        }
        else
        {
            Debug.LogError("Không tìm thấy file Ingredients.json trong Resources");
        }
    }

    // 1. Tìm Sprite trong Resources bằng spriteID
    public Sprite GetSpriteByID(string spriteID)
    {
        // Giả sử spriteID chính là tên file sprite trong thư mục Resources/Sprites/
        return Resources.Load<Sprite>($"Sprites/{spriteID}");
    }

    // 2. Lấy điểm 5 vị của nguyên liệu
    public Dictionary<string, int> GetFlavorScores(string spriteID)
    {
        if (ingredientDictionary.TryGetValue(spriteID, out Ingredient ingredient))
        {
            return new Dictionary<string, int>
            {
                { "sweet", ingredient.sweet },
                { "salty", ingredient.salty },
                { "sour", ingredient.sour },
                { "bitter", ingredient.bitter },
                { "umami", ingredient.umami }
            };
        }
        return null;
    }

    // 3. Thêm nguyên liệu vào danh sách đã chọn
    public void SelectIngredient(string spriteID)
    {
        if (ingredientDictionary.TryGetValue(spriteID, out Ingredient ingredient))
        {
            selectedIngredients.Add(ingredient);
            Debug.Log($"Đã chọn: {ingredient.spriteName}");
        }
    }

    // 4. Tính tổng điểm 5 vị của tất cả nguyên liệu đã chọn
    public Dictionary<string, int> CalculateTotalFlavors()
    {
        Dictionary<string, int> totalFlavors = new Dictionary<string, int>
        {
            { "sweet", 0 },
            { "salty", 0 },
            { "sour", 0 },
            { "bitter", 0 },
            { "umami", 0 }
        };

        foreach (var ingredient in selectedIngredients)
        {
            totalFlavors["sweet"] += ingredient.sweet;
            totalFlavors["salty"] += ingredient.salty;
            totalFlavors["sour"] += ingredient.sour;
            totalFlavors["bitter"] += ingredient.bitter;
            totalFlavors["umami"] += ingredient.umami;
        }

        return totalFlavors;
    }

    // 5. Lấy thông tin nguyên liệu bằng spriteID
    public Ingredient GetIngredientInfo(string spriteID)
    {
        ingredientDictionary.TryGetValue(spriteID, out Ingredient ingredient);
        return ingredient;
    }

    // 6. Xóa tất cả nguyên liệu đã chọn
    public void ClearSelectedIngredients()
    {
        selectedIngredients.Clear();
    }

    // 7. In thông tin tổng
    public void PrintTotalFlavors()
    {
        var totals = CalculateTotalFlavors();
        Debug.Log($"Tổng điểm vị: Ngọt={totals["sweet"]}, Mặn={totals["salty"]}, Chua={totals["sour"]}, Đắng={totals["bitter"]}, Umami={totals["umami"]}");
    }

    // 8. Lấy danh sách nguyên liệu theo category
    public List<Ingredient> GetIngredientsByCategory(string category)
    {
        return ingredientDictionary.Values
            .Where(ingredient => ingredient.category == category)
            .ToList();
    }
}