using UnityEngine;

public class IncioJugador : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int indexJugador = PlayerPrefs.GetInt("JugadorIndex");
        Instantiate(GameManager1.Instance.players[indexJugador].personajeJugable, transform.position,Quaternion.identity);
    }


    
}
