using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuSeleccionPersonaje : MonoBehaviour
{
    private int index;
    [SerializeField] private Image imagen;
    [SerializeField] private TextMeshProUGUI nombre;
    private GameManager1 gameManager1;

    private void Start()
    {
        gameManager1 = GameManager1.Instance;

        index = PlayerPrefs.GetInt("jugadorIndex");

        if (index > gameManager1.players.Count - 1 )
        {
            index = 0;
        }
        CambiarPantalla();
    }

    private void CambiarPantalla()
    {
        PlayerPrefs.SetInt("JugadorIndex", index);
        imagen.sprite = gameManager1.players[index].imagen;
        nombre.text = gameManager1.players[index].nombre;
    }

    public void SiguientePersonaje()
    {
        if(index == gameManager1.players.Count - 1)
        {
            index = 0;
        }
        else
        {
            index += 1;
        }
        CambiarPantalla();
    }
    public void AnteriorPersonaje()
    {
        if (index == 0)
        {
            index = gameManager1.players.Count - 1;
        }
        else
        {
            index -= 1;
        }
        CambiarPantalla();
    }

    public void IniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
