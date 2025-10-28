using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicManager : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public float gameTime;


    private void Update()
    {
        gameTime += Time.deltaTime;
    }

    private void OnEnable()
    {
        GameEvents.onPointsEarned += addScore;
    }

    private void OnDisable()
    {
        GameEvents.onPointsEarned -= addScore;
    }

    [ContextMenu("Increase Score")]  
    private void addScore(int addNumber)
    {

        playerScore += addNumber;
        scoreText.text = playerScore.ToString();
    }

    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}
