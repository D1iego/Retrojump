using System.Collections.Generic;
using UnityEngine;

public class GameManager1 : MonoBehaviour
{
    public static GameManager1 Instance;
    public List<SPlayer> players;

    private void Awake()
    {
        if(GameManager1.Instance == null)
        {
            GameManager1.Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
