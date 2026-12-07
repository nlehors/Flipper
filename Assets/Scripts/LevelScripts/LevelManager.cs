using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject ballPrefab;
    public int lifeCount = 3;
    public TextMeshProUGUI lifeCountText;
    public TextMeshProUGUI gameWinText;
    public Transform spawnPosition1;
    public Transform spawnPosition2;
    public Transform spawnPosition3;
    public Transform spawnPosition4;
    public Transform spawnPosition5;

    public int level = 1;

    void Start()
    {
        level = 1; //Sets level to 1 so the first spawn position is always spawnPosition1
        SpawnBall();
        RefreshLifeCountText();
    }
   public void LoseLife()
    {
        Debug.Log("Lose Life");

        lifeCount -= 1;

        if (lifeCount > -1)
        {
            SpawnBall();
            RefreshLifeCountText();
        }
        else
        {
            lifeCountText.text = "GAME OVER!";
        }
        
        
    }

   public void SpawnBall()
    {
        if (level == 1)
        Instantiate(ballPrefab, spawnPosition1.position, Quaternion.identity); //If level is 1, sets the spawn to spawnPosition1
        else if (level == 2)
        Instantiate(ballPrefab, spawnPosition2.position, Quaternion.identity);//same but for spawnPosition2
        else if (level == 3)
        Instantiate(ballPrefab, spawnPosition3.position, Quaternion.identity);// for 3
        else if (level == 4)
            Instantiate(ballPrefab, spawnPosition4.position, Quaternion.identity);// for 4
        else if (level == 5)
            Instantiate(ballPrefab, spawnPosition5.position, Quaternion.identity);// for 5
    }

    void RefreshLifeCountText()
    {
        lifeCountText.text = " Lives : " + lifeCount.ToString();
    }

    public void GameWin()
    {
    }

    public void ChangeLevel()
    {
        level++; //Changes the spawn to the next spawnPosition
    }
}
