using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool _gameOver;
    public int _score;
    public TextMeshProUGUI _scoreText;
    
    public void AddScore(int catLvl)
    {
        _score = _score + (catLvl + 1) * (catLvl + 2) / 2;
        _scoreText.text = _score.ToString();
    }

    public void GameOver(bool b)
    {
        _gameOver = b;
    }
}
