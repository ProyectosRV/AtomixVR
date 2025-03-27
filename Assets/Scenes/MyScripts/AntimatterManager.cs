using UnityEngine;

public class AntimatterManager : MonoBehaviour
{
    public static AntimatterManager instance;
    private int antimatter = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddAntimatter(int amount)
    {
        antimatter += amount;
        Debug.Log("+1 antimateria. Total: " + antimatter);
    }

    public bool UseAntimatter()
    {
        if (antimatter > 0)
        {
            antimatter--;
            Debug.Log("Antimateria usada. Quedan: " + antimatter);
            return true;
        }
        else
        {
            Debug.Log("No hay antimateria disponible.");
            return false;
        }
    }

    public int GetAntimatter()
    {
        return antimatter;
    }
}
