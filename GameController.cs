using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public GameObject Enemy;

    public float spawnTime;

    float m_spawnTime;

    int m_score;

    bool m_isGameOver;

    UIManager m_UI;

    // Start is called before the first frame update
    void Start()
    {
        m_spawnTime = 0;
        m_UI = FindObjectOfType<UIManager>();
        m_UI.SetScoreText("Score: " +  m_score);
    }

    // Update is called once per frame
    void Update()
    {
        if (m_isGameOver)
        {
            m_spawnTime = 0;
            m_UI.ShowGameOverPanel(true);
            return;
        }

        m_spawnTime -= Time.deltaTime;

        if(m_spawnTime <= 0)
        {
            SpawnEnemy();

            m_spawnTime = spawnTime;
        }
    }

    public void SpawnEnemy()
    {
        float randXpos = Random.Range(-7f, 7f);

        Vector2 SpawnPos = new Vector2(randXpos, 5.8f);

        if (Enemy)
        {
            Instantiate(Enemy, SpawnPos, Quaternion.identity);
        }
    }

    public void SetScore(int value)
    {
        m_score = value;
    }

    public int GetScore()
    {
        return m_score;
    }

    public void ScoreIncrement()
    {
        m_score++;

        m_UI.SetScoreText("Score: " + m_score);
    }

    public void SetGameOverState(bool State)
    {
        m_isGameOver = State;
    }

    public bool IsGameOver()
    {
        return m_isGameOver; 
    }

    public void Again()
    {
        SceneManager.LoadScene("GamePlay");
    }
}
