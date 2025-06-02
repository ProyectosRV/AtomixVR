using UnityEngine;

public class LayerValidator : MonoBehaviour
{
    public string parentObjectName = "SpawnArea"; // 🔁 Cambia por el nombre de tu objeto padre
    public string expectedLayerName = "Interactuable";

    void Start()
    {
        int expectedLayer = LayerMask.NameToLayer(expectedLayerName);

        GameObject parent = GameObject.Find("SpawnArea");
        if (parent == null)
        {
            Debug.LogError($"❌ No se encontró el objeto padre con nombre '{parentObjectName}'");
            return;
        }

        Debug.Log($"🔍 Revisando hijos de '{parentObjectName}'...");
        Debug.Log("Cantidad de hijos: " + parent.transform.childCount);
        int incorrectCount = 0;
         foreach (Transform child in parent.transform)
        {
            if (child.gameObject.layer != expectedLayer)
            {
                Debug.LogWarning($"⚠️ El objeto '{child.name}' está en la capa '{LayerMask.LayerToName(child.gameObject.layer)}', debería estar en '{expectedLayerName}'");
                incorrectCount++;
            }
        }

        if (incorrectCount == 0)
            Debug.Log($"✅ Todos los hijos de '{parentObjectName}' están en la capa '{expectedLayerName}'");
        else
            Debug.Log($"🔔 Se encontraron {incorrectCount} objetos con capa incorrecta.");
    }
}
