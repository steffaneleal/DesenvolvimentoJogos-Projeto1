using UnityEngine;
using UnityEngine.SceneManagement;

public class scriptGameOver : MonoBehaviour
{
    public void jogarNovamente()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(1); // Principal
    }

    public void voltarAoMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0); // Menu
    }

    public void sair()
    {
        Application.Quit();
    }
}
