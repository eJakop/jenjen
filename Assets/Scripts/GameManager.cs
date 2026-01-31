using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool _gameOver;
    
    public void GameOver(bool b)
    {
        _gameOver = b;
    }
}
