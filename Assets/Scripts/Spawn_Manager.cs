using UnityEngine;

public class Spawn_Manager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;
    private float spawnRange = 9;
    public int enemyCount;
    public int waveNumber = 1;
    void Start()
    {
        spawnEnemy(waveNumber);
        spawnPowerup();
    }

    // Update is called once per frame
    void Update()
    {
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        if(enemyCount == 0)
        {
            waveNumber++;
            
            spawnEnemy(waveNumber);
            spawnPowerup();
        }
    }

    private Vector3 Generate_spawn_position()
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        enemyPrefab.transform.localScale = Random.Range(0.5f, 2.0f) * Vector3.one;
        return randomPos;
    }

    void spawnEnemy(int enemywavecount)
    {
        for(int i=0;i<enemywavecount;i++)
        {
            Instantiate(enemyPrefab, Generate_spawn_position(), enemyPrefab.transform.rotation);
        }
    }
    void spawnPowerup()
    {
        Instantiate(powerupPrefab, Generate_spawn_position(), powerupPrefab.transform.rotation);
    }


}
