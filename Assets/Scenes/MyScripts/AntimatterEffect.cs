using UnityEngine;

public class AntimatterEffect : MonoBehaviour
{
    public void TriggerAntimatter()
    {
        if (!AntimatterManager.instance.UseAntimatter()) return;

        GameObject[] allAtoms = GameObject.FindGameObjectsWithTag("Element");
        int atomsToDestroy = allAtoms.Length / 2;

        for (int i = 0; i < atomsToDestroy; i++)
        {
            GameObject target = allAtoms[i];
            if (target != null)
            {
                Destroy(target);
            }
        }

        ScoreManager.instance.AddScore(atomsToDestroy * 3); // Sumar puntos por destrucción
        Debug.Log("Antimateria activada. Atomos eliminados: " + atomsToDestroy);
    }
}
