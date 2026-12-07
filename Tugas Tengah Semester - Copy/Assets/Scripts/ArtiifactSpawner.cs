
using System.Collections;
using UnityEngine;

public class ArtifactSpawner : MonoBehaviour
{
    public static ArtifactSpawner Instance;

    public GameObject artifactPrefab;
    public Transform[] spawnPoints;

    public float spawnDelay = 0.25f;
    public bool avoidPreviousSpawn = true;

    private GameObject activeArtifact;
    private int lastIndex = -1;
    private bool spawnPending;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SpawnArtifact();
    }

    public void ArtifactCollected()
    {
        activeArtifact = null;

        if (!spawnPending)
            StartCoroutine(SpawnAfterDelay());
    }

    IEnumerator SpawnAfterDelay()
    {
        spawnPending = true;

        yield return new WaitForSeconds(spawnDelay);

        spawnPending = false;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
            yield break;

        SpawnArtifact();
    }

    void SpawnArtifact()
    {
        if (artifactPrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
        {
            Debug.LogError("Spawner belum dikonfigurasi!");
            return;
        }

        if (activeArtifact != null) return;

        int index = Random.Range(0, spawnPoints.Length);

        if (avoidPreviousSpawn &&
            lastIndex >= 0 &&
            spawnPoints.Length > 1)
        {
            int offset = Random.Range(1, spawnPoints.Length);
            index = (lastIndex + offset) % spawnPoints.Length;
        }

        if (spawnPoints[index] == null)
        {
            Debug.LogError("Spawn Point kosong!");
            return;
        }

        lastIndex = index;

        activeArtifact = Instantiate(
            artifactPrefab,
            spawnPoints[index].position,
            Quaternion.identity
        );
    }
}
