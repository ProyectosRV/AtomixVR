using System.Collections.Generic;
using UnityEngine;

public static class ElementSelector
{
    private static float minusChance = 0f;
    private static float plusChance = 0.13f; // acumulada (0.07f + 0.13f = 0.20f)

    public static string GetRandomElement(bool CanMinus, bool inicial)
    {
        float rand = Random.value;

        if ((rand < minusChance) && CanMinus){
            minusChance = 0f;
            plusChance = 0.13f;
            return "-";
        }
        else if (rand < minusChance + plusChance){
            plusChance = 0.13f;
            return "+";
        }
        else{
            minusChance += 0.065f;
            plusChance += 0.08f;
            return ElementRangeTracker.GetRandomElementInRange(inicial);
        }
    }

    public static bool IsSpecial(string elementName)
    {
        return elementName == "+" || elementName == "-";
    }

    public static bool IsMinus(string elementName) => elementName == "-";
    public static bool IsPlus(string elementName) => elementName == "+";
}
