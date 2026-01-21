using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SandwichBuilder : MonoBehaviour
{
    [Header("References")]
    public IngredientManager ingredientManager;

    
    [Header("Customizable Elements")]
    public List<customizableElement> ingredientElements; // Các phần tử có thể tùy chỉnh
    
    [Header("Taste UI Items")]
    public TasteItemUI sweetUI;
    public TasteItemUI saltyUI;
    public TasteItemUI sourUI;
    public TasteItemUI bitterUI;
    public TasteItemUI umamiUI;
    
    private Dictionary<string, Ingredient> selectedIngredients = new Dictionary<string, Ingredient>();
    
    void Awake()
    {
        if (ingredientManager == null)
            ingredientManager = FindAnyObjectByType<IngredientManager>();
        
        RecalculateAndUpdateUI();
    }

    void Start()
    {
        Debug.Log($"SandwichBuilder instance: {GetInstanceID()}");

       foreach (var element in ingredientElements)
        {
            element.OnSpriteChanged += OnIngredientChanged;
        }
        
        RecalculateAndUpdateUI();
    }
    
    // Phương thức gọi khi có nguyên liệu được chọn/thay đổi
    public void OnIngredientChanged(customizableElement element)
    {
        Ingredient ingredient = element.GetCurrentIngredient();

        string category = element._type.ToString();
        if (ingredient != null)
            selectedIngredients[category] = ingredient;
        else
            selectedIngredients.Remove(category);
    
        RecalculateAndUpdateUI();
    }
    
    // Cập nhật nguyên liệu đã chọn theo loại
    void UpdateSelectedIngredient(string category, string spriteID)
    {
        // Xóa nguyên liệu cũ cùng loại nếu có
        if (selectedIngredients.ContainsKey(category))
        {
            selectedIngredients.Remove(category);
        }
        
        // Thêm nguyên liệu mới
        Ingredient ingredient = ingredientManager.GetIngredientInfo(spriteID);
        if (ingredient != null)
        {
            selectedIngredients[category] = ingredient;
        }
    }
    
    void RecalculateAndUpdateUI()
    {
        int totalSweet = 0, 
        totalSalty = 0, 
        totalSour = 0, 
        totalBitter = 0, 
        totalUmami = 0;

        foreach (var ingredient in selectedIngredients.Values)
        {
            if (ingredient == null) continue;

            totalSweet += ingredient.sweet;
            totalSalty += ingredient.salty;
            totalSour += ingredient.sour;
            totalBitter += ingredient.bitter;
            totalUmami += ingredient.umami;
        }

        UpdateUI(totalSweet, totalSalty, totalSour, totalBitter, totalUmami);
    }

    public void ResetAll()
    {
        selectedIngredients.Clear();
        RecalculateAndUpdateUI();
    }
    
    public void UpdateUI(int sweet, int salty, int sour, int bitter, int umami)
    {
        sweetUI.SetValue(sweet);
        saltyUI.SetValue(salty);
        sourUI.SetValue(sour);
        bitterUI.SetValue(bitter);
        umamiUI.SetValue(umami);
    }

    // Lấy spriteID từ Sprite (cần cấu hình mapping)
    string GetSpriteIDFromSprite(Sprite sprite)
    {
        // Cách 1: Dùng tên sprite làm ID (nếu đặt tên đúng)
        if (sprite != null)
        {
            string spriteName = sprite.name;
            // Map sprite name to spriteID từ JSON
            // Ví dụ: "bread_english_muffin" -> "breads-bot_0"
            return MapSpriteNameToID(spriteName);
        }
        return "";
    }
    
    // Mapping từ tên sprite sang spriteID
    string MapSpriteNameToID(string spriteName)
    {
        // Tạo dictionary mapping dựa trên JSON data
        // Hoặc đặt tên sprite trùng với spriteID trong Resources
        return spriteName; // Nếu đặt tên sprite trùng với spriteID
    }
    
    // Reset tất cả nguyên liệu
    public void ResetAllIngredients()
    {
        selectedIngredients.Clear();
        RecalculateAndUpdateUI();
    }
    
    
    // Lấy danh sách nguyên liệu đã chọn (debug/inspection)
    public string GetSelectedIngredientsList()
    {
        string result = "Selected Ingredients:\n";
        foreach (var kvp in selectedIngredients)
        {
            result += $"- {kvp.Key}: {kvp.Value.spriteName}\n";
        }
        return result;
    }
}