using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int maxSpheres = 30;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X)) // nueva tecla para antimateria
        {
            FindFirstObjectByType<AntimatterEffect>()?.TriggerAntimatter();
        }

        if (CheckGameOver())
        {
            Debug.Log("Game Over! Restarting...");
            RestartGame();
        }
    }

    bool CheckGameOver()
    {
        return GameObject.FindGameObjectsWithTag("Element").Length >= maxSpheres;
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
