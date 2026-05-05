using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void ReiniciarNivel()
    {
        // FUNDAMENTAL: Descongelar el tiempo antes de recargar, si no el juego empezará pausado
        Time.timeScale = 1f;

        // Recarga la escena en la que estás ahora mismo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
