using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public partial class ElementSpawner : MonoBehaviour
{
    public static ElementSpawner instance;
    public static Dictionary<string, int> staticElementTable;

    public GameObject spherePrefab;
    public Transform spawnArea;
    public Transform playingRing;
    public Transform playingRingSpawnPoint;
    public int initialElements = 6;
    private int highestElementIndex = 3;
    private static int elementCount = 0;
    private DiskElementManager diskManager;
    private int masIniciales = 0;
    private string elementoAnterior = "";
    private bool comparar = false;
    private static Dictionary<int, string> atomicNumberToElement;

    private static Dictionary<string, int> elementTable = new Dictionary<string, int>
    {
        { "H", 1 }, { "He", 2 }, { "Li", 3 }, { "Be", 4 }, { "B", 5 }, { "C", 6 }, { "N", 7 }, { "O", 8 }, { "F", 9 }, { "Ne", 10 },
        { "Na", 11 }, { "Mg", 12 }, { "Al", 13 }, { "Si", 14 }, { "P", 15 }, { "S", 16 }, { "Cl", 17 }, { "Ar", 18 }, { "K", 19 }, { "Ca", 20 },
        { "Sc", 21 }, { "Ti", 22 }, { "V", 23 }, { "Cr", 24 }, { "Mn", 25 }, { "Fe", 26 }, { "Co", 27 }, { "Ni", 28 }, { "Cu", 29 }, { "Zn", 30 },
        { "Ga", 31 }, { "Ge", 32 }, { "As", 33 }, { "Se", 34 }, { "Br", 35 }, { "Kr", 36 }, { "Rb", 37 }, { "Sr", 38 }, { "Y", 39 }, { "Zr", 40 },
        { "Nb", 41 }, { "Mo", 42 }, { "Tc", 43 }, { "Ru", 44 }, { "Rh", 45 }, { "Pd", 46 }, { "Ag", 47 }, { "Cd", 48 }, { "In", 49 }, { "Sn", 50 },
        { "Sb", 51 }, { "Te", 52 }, { "I", 53 }, { "Xe", 54 }, { "Cs", 55 }, { "Ba", 56 }, { "La", 57 }, { "Ce", 58 }, { "Pr", 59 }, { "Nd", 60 },
        { "Pm", 61 }, { "Sm", 62 }, { "Eu", 63 }, { "Gd", 64 }, { "Tb", 65 }, { "Dy", 66 }, { "Ho", 67 }, { "Er", 68 }, { "Tm", 69 }, { "Yb", 70 },
        { "Lu", 71 }, { "Hf", 72 }, { "Ta", 73 }, { "W", 74 }, { "Re", 75 }, { "Os", 76 }, { "Ir", 77 }, { "Pt", 78 }, { "Au", 79 }, { "Hg", 80 },
        { "Tl", 81 }, { "Pb", 82 }, { "Bi", 83 }, { "Po", 84 }, { "At", 85 }, { "Rn", 86 }, { "Fr", 87 }, { "Ra", 88 }, { "Ac", 89 }, { "Th", 90 },
        { "Pa", 91 }, { "U", 92 }, { "Np", 93 }, { "Pu", 94 }, { "Am", 95 }, { "Cm", 96 }, { "Bk", 97 }, { "Cf", 98 }, { "Es", 99 }, { "Fm", 100 },
        { "Md", 101 }, { "No", 102 }, { "Lr", 103 }
    };

    private List<string> elementKeys;

    void Start()
    {
        atomicNumberToElement = elementTable.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
        diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
        instance = this;
        staticElementTable = elementTable;
        elementKeys = new List<string>(elementTable.Keys);
        SpawnInitialElements();
    }

    void SpawnInitialElements()
    {
        if (playingRingSpawnPoint == null || playingRing == null) return;

        float angleStep = 360f / initialElements;
        float radius = playingRing.localScale.x * 0.5f - 0.35f;

        for (int i = 0; i < initialElements; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 localOffset = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Vector3 worldPos = playingRingSpawnPoint.position +
                               playingRingSpawnPoint.right * localOffset.x +
                               playingRingSpawnPoint.forward * localOffset.z +
                               playingRingSpawnPoint.up * 0.55f;

            SpawnElementAtPosition(worldPos, i, true);
        }
    }

    void SpawnElementAtPosition(Vector3 position, int i, bool inicial = false)
    {
        string element;
        do
        {
            element = ElementSelector.GetRandomElement(false, true);
        } while ((element == "+" && (masIniciales > 0 || i == 0 || i == initialElements - 1)) ||
                (comparar && element == elementoAnterior));
        if (comparar) comparar = false;
        if (element == "+")
        {
            comparar = true;
            masIniciales++;
        }
        else
        {
            elementoAnterior = element;
        }
        GameObject newSphere = Instantiate(spherePrefab, position, Quaternion.identity, spawnArea);
        newSphere.GetComponent<Element>().SetElement(element);
        if (inicial){
            newSphere.GetComponent<ElementMovement>().esInteractuable = false;
            newSphere.GetComponent<ElementMovementOculus>().esInteractuable = false;
            Esfera esferaScript = newSphere.GetComponent<Esfera>();
            esferaScript.DisableRayGrabChildren();
        }
        if (newSphere == null) Debug.Log("Somos null");
        if (diskManager == null) diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>(); 
        diskManager.AgregarEsferaAlDisco(newSphere, i, true, false);
        if (!newSphere.GetComponent<ElementMovement>().esInteractuable || 
            !newSphere.GetComponent<ElementMovementOculus>().esInteractuable)
        {
            Esfera esferaScript = newSphere.GetComponent<Esfera>();
            esferaScript.DisableRayGrabChildren();
        }
    }

    public int GetHighestElementIndex() => highestElementIndex;
    public List<string> GetElementKeys() => elementKeys;

    public static string GetElementByAtomicNumber(int atomicNumber)
    {
        Debug.Log("Diccionario de elementos: " + string.Join(", ", atomicNumberToElement.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
        Debug.Log($"Buscando elemento con número atómico: {atomicNumber}");
        if (atomicNumberToElement.TryGetValue(atomicNumber, out var name))
            return name;
        return "Unknown";
    }

    // Devuelve el número atómico de un elemento o 0 si es un '+ y -1 si es un '-'
    public static int GetAtomicNumber(string elementName)
    {
        if (elementName == "+") return 0;
        if (elementName == "-") return -1;
        if (elementName == "") return -2;
        return elementTable.ContainsKey(elementName) ? elementTable[elementName] : 0;
    }
    public static int GetID() => elementCount++;

    public int calcularPosicion(Vector3 particulaActual)
    {
        GameObject spawnArea = GameObject.Find("SpawnArea");
        if (spawnArea == null)
        {
            Debug.LogError("No se encontró el objeto SpawnArea en la escena.");
            return -1;
        }

        float menorDistancia = float.MaxValue;
        float segundaMenorDistancia = float.MaxValue;
        Transform hijoConMenorDistancia = null;
        Transform hijoConSegundaMenorDistancia = null;
        
        Debug.Log("Cantidad de hijos en SpawnArea: " + spawnArea.transform.childCount);

        if(spawnArea.transform.childCount < 3) return 0;
        
        foreach (Transform child in spawnArea.transform)
        {
            Debug.Log("Posición hijo: " + child.position);
            if (child.position != particulaActual)
            {
                float distancia = Vector3.Distance(particulaActual, child.position);
                if (distancia < menorDistancia)
                {
                    hijoConSegundaMenorDistancia = hijoConMenorDistancia;
                    segundaMenorDistancia = menorDistancia;

                    menorDistancia = distancia;
                    hijoConMenorDistancia = child;
                }
                else if (distancia < segundaMenorDistancia)
                {
                    segundaMenorDistancia = distancia;
                    hijoConSegundaMenorDistancia = child;
                }
            }
        }

        if (hijoConMenorDistancia == null || hijoConSegundaMenorDistancia == null)
        {
            Debug.LogError("No se encontraron suficientes hijos en SpawnArea para calcular la posición.");
            return -1;
        }

        Debug.Log("Hijos más cercanos: " + hijoConMenorDistancia.position + " y " + hijoConSegundaMenorDistancia.position);
        Element elem1 = hijoConMenorDistancia.GetComponent<Element>();
        Element elem2 = hijoConSegundaMenorDistancia.GetComponent<Element>();
        if (elem1 == null || elem2 == null)
        {
            Debug.LogError("Uno de los elementos en PosIntermedia es null.");
            return -1;
        }
        if (diskManager == null) diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
        return diskManager.PosIntermedia(elem1, elem2);
    }
}   