using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool GameOver { get; private set; }
    public string Result { get; private set; } = "";
    int blueTowers = 0, redTowers = 0;
    float spawnTimer;
    void Awake() { Instance = this; }
    void Update()
    {
        if (GameOver) return;
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= 13f) { spawnTimer = 0; SpawnWave(); }
    }
    void SpawnWave()
    {
        for (int i = -1; i <= 1; i++)
        {
            GameFactory.CreateMinion(Team.Blue, new Vector3(i * 1.3f, 0, -13f));
            GameFactory.CreateMinion(Team.Red, new Vector3(i * 1.3f, 0, 13f));
        }
    }
    public void StructureDestroyed(Team team)
    {
        if (team == Team.Blue) blueTowers++; else redTowers++;
        if (blueTowers >= 3) EndGame("失败！己方基地被摧毁");
        if (redTowers >= 3) EndGame("胜利！敌方基地被摧毁");
    }
    public void EndGame(string result) { GameOver = true; Result = result; }
}
