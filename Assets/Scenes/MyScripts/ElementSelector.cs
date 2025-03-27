using System.Collections.Generic;
using UnityEngine;

public static class ElementSelector
{
    // Probabilidades: 7% "-", 13% "+", 80% elemento normal
    const float minusChance = 0.07f;
    const float plusChance = 0.13f; // acumulada (0.07f + 0.13f = 0.20f)

    public static string GetRandomElement(bool CanMinus)
    {
        float rand = Random.value;

        if ((rand < minusChance) && CanMinus)
            return "-";
        else if (rand < minusChance + plusChance)
            return "+";
        else
            return ElementRangeTracker.instance.GetRandomElementInRange();
    }

    public static bool IsSpecial(string elementName)
    {
        return elementName == "+" || elementName == "-";
    }

    public static bool IsMinus(string elementName) => elementName == "-";
    public static bool IsPlus(string elementName) => elementName == "+";
}
