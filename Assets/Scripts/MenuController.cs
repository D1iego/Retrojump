using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    void Start()
    {
        Debug.Log("RetroJump | MenuPrincipal");
        var primera = GameObject.Find("Level1-1");
        if (!primera) return;
        var tarjeta = primera.GetComponentInChildren<CambiarEscena>();
        if (tarjeta) primera.transform.position -= Vector3.right * tarjeta.transform.position.x;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Alpha1))
            SceneManager.LoadScene("Nivel#1");
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SceneManager.LoadScene("Escena#2");
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SceneManager.LoadScene("MainScene");
    }

    // Esta función la van a usar tus botones para guardar el personaje
    public void SeleccionarPersonaje(int personajeIndex)
    {
        // Guarda el número del personaje en la memoria del juego
        PlayerPrefs.SetInt("PersonajeElegido", personajeIndex);
        
        // Carga tu escena de juego
        //  (Asegúrate de que se llame así)
    }
}
