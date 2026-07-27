using UnityEngine;

[CreateAssetMenu(fileName = "SubwaveData", menuName = "Scriptable Objects/SubwaveData")]
public class SubwaveData : ScriptableObject
{
    public EnemyType enemyType;
    public float spawnInterval;
    public int enemiesPerWave;
    public AudioClip waveSpawnClip;
    public PathEnum path;
}
