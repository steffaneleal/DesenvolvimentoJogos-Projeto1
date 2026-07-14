using UnityEngine;
using UnityEngine.SceneManagement;

public class scriptMenu : MonoBehaviour
{
    public void iniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(1); // Principal
    }

    public void sair()
    {
        Application.Quit();
    }
}
