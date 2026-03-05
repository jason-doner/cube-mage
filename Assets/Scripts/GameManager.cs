using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Button[] mageSelections;
    public GameObject mageSelectionScreen;
    public GameObject gameOverScreen;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    private SpawnManager spawnManager;
    private CooldownUI cooldownUI;

    // ENCAPSULATION
    private bool m_isGameActive = false;
    public bool IsGameActive
    {
        get { return m_isGameActive; }
        set { m_isGameActive = value; }
    }

    private int score = 0;
    private int highScore = 0;
    private bool newHighScore = false;

    private void Awake()
    {
        Instance = this;
        LoadHighScore();
        scoreText.text = $"Score: {score}";
        highScoreText.text = $"High Score: {highScore}";        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
        cooldownUI = GameObject.Find("Cooldown Fill").GetComponent<CooldownUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator EnemySpawner()
    {
        while (m_isGameActive)
        {
            yield return new WaitForSeconds(spawnManager.enemySpawnDelay);
            spawnManager.SpawnEnemy();
        }
    }

    public void SelectEarthMage()
    {
        GameObject player = Instantiate(spawnManager.playerPrefabs[0]);
        ObjectPooler.SharedInstance.SetObjectToPool(player.GetComponent<EarthMage>().projectile);
        player.name = "Player";
        mageSelectionScreen.SetActive(false);
        m_isGameActive = true;
        cooldownUI.setMageScript(player.GetComponent<Mage>());
        cooldownUI.GetComponent<Image>().color = Color.green;
        StartCoroutine("EnemySpawner");
    }

    public void SelectFireMage()
    {
        GameObject player = Instantiate(spawnManager.playerPrefabs[1]);
        ObjectPooler.SharedInstance.SetObjectToPool(player.GetComponent<FireMage>().projectile);
        player.name = "Player";
        mageSelectionScreen.SetActive(false); 
        m_isGameActive = true;
        cooldownUI.setMageScript(player.GetComponent<Mage>());
        cooldownUI.GetComponent<Image>().color = Color.red;
        StartCoroutine("EnemySpawner");
    }

    public void SelectWaterMage()
    {
        GameObject player = Instantiate(spawnManager.playerPrefabs[2]);
        ObjectPooler.SharedInstance.SetObjectToPool(player.GetComponent<WaterMage>().projectile);
        player.name = "Player";
        mageSelectionScreen.SetActive(false);
        m_isGameActive = true;
        cooldownUI.setMageScript(player.GetComponent<Mage>());
        cooldownUI.GetComponent<Image>().color = Color.blue;
        StartCoroutine("EnemySpawner");
    }

    public void SelectWindMage()
    {
        GameObject player = Instantiate(spawnManager.playerPrefabs[3]);
        ObjectPooler.SharedInstance.SetObjectToPool(player.GetComponent<WindMage>().projectile);
        player.name = "Player";
        mageSelectionScreen.SetActive(false);
        m_isGameActive = true;
        cooldownUI.setMageScript(player.GetComponent<Mage>());
        cooldownUI.GetComponent<Image>().color = Color.gray;
        StartCoroutine("EnemySpawner");
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = $"Score: {score}";

        if (score > highScore)
        {
            newHighScore = true;
            highScore = score;
            highScoreText.text = $"High Score: {highScore}";
        }
    }

    public void GameOver()
    {
        if (newHighScore)
        {
            SaveHighScore();
        }
        m_isGameActive = false;
        StopCoroutine("EnemySpawner");
        gameOverScreen.SetActive(true);
    }

    [System.Serializable]
    class SaveData
    {
        public int highScore;
    }

    public void SaveHighScore()
    {
        SaveData data = new SaveData();
        data.highScore = highScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/cubemagesavefile.json", json);
    }

    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/cubemagesavefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            highScore = data.highScore;
        }
    }
}
