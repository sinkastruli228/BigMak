using UnityEngine;

public class BurgerChecker : MonoBehaviour
{
    public string CheckBurger(string ingredient1, string ingredient2, string ingredient3, string ingredient4)
    {
        string[] cheeseburgerIngredients = { "сыр", "кетчуп", "котлета", "огурец" };
        string[] bigMacIngredients = { "специальный соус", "булочка с кунжутом", "две котлеты" };
        string[] inputIngredients = { ingredient1, ingredient2, ingredient3, ingredient4 };
        
        if (CheckAllIngredientsMatch(inputIngredients, cheeseburgerIngredients))
        {
            return "чизбургер";
        }
        
        if (CheckAllIngredientsMatch(inputIngredients, bigMacIngredients))
        {
            return "биг мак";
        }
        
        return null;
    }
    
    private bool CheckAllIngredientsMatch(string[] input, string[] required)
    {
        foreach (string reqIngredient in required)
        {
            bool found = false;
            foreach (string inputIngredient in input)
            {
                if (reqIngredient == inputIngredient)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                return false;
            }
        }
        return true;
    }
    
    void Start()
    {
        DemoBurgerChecking();
    }
    
    void DemoBurgerChecking()
    {
        Debug.Log("=== Демонстрация проверки бургеров ===");
        
        string result1 = CheckBurger("сыр", "кетчуп", "котлета", "огурец");
        Debug.Log($"Тест 1 (чизбургер правильный): {result1}");
        
        string result2 = CheckBurger("огурец", "сыр", "кетчуп", "котлета");
        Debug.Log($"Тест 2 (чизбургер случайный): {result2}");
        
        string result3 = CheckBurger("специальный соус", "булочка с кунжутом", "две котлеты", "салат");
        Debug.Log($"Тест 3 (биг мак): {result3}");
        
        string result4 = CheckBurger("сыр", "кетчуп", "котлета", "салат");
        Debug.Log($"Тест 4 (неполный чизбургер): {result4}");
        
        string result5 = CheckBurger("специальный соус", "булочка с кунжутом", "лук", "салат");
        Debug.Log($"Тест 5 (неполный биг мак): {result5}");
        
        string result6 = CheckBurger("огурцы", "салат", "лук", "помидор");
        Debug.Log($"Тест 6 (другие ингредиенты): {result6}");
        
        Debug.Log("=== Конец демонстрации ===");
    }
    
    public void TestBurgerCombination(string ing1, string ing2, string ing3, string ing4)
    {
        string result = CheckBurger(ing1, ing2, ing3, ing4);
        
        if (result != null)
        {
            Debug.Log($"Поздравляем! Вы создали: {result}");
        }
        else
        {
            Debug.Log("Такого бургера нет в меню. Попробуйте другие ингредиенты!");
        }
    }
}