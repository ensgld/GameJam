using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] float deathDelay = 1f;

    [Header("The Cave Remembers")]
    [SerializeField] GameObject deathMushroomPrefab;
    [SerializeField] float mushroomYOffset = 0.25f;

    Dictionary<int, List<Vector3>> deathLocations = new Dictionary<int, List<Vector3>>();

    void Awake()
    {
        int numGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;

        if (numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void RecordDeathLocation(Vector3 deathPosition)
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (!deathLocations.ContainsKey(sceneIndex))
        {
            deathLocations[sceneIndex] = new List<Vector3>();
        }

        Vector3 spawnPos = deathPosition + new Vector3(0f, mushroomYOffset, 0f);
        deathLocations[sceneIndex].Add(spawnPos);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (deathMushroomPrefab == null) return;

        if (deathLocations.TryGetValue(scene.buildIndex, out List<Vector3> positions))
        {
            foreach (Vector3 pos in positions)
            {
                Instantiate(deathMushroomPrefab, pos, Quaternion.identity);
            }
        }
    }

    public void ProcessPlayerDeath()
    {
        StartCoroutine(RestartAfterDelay());
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(deathDelay);

        if (playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            ResetGameSession();
        }
    }

    void TakeLife()
    {
        playerLives--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void ResetGameSession()
    {
        deathLocations.Clear(); // Level1 yüklenmeden önce eski mantarları temizle
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }
}