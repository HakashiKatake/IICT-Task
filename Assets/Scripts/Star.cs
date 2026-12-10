
using UnityEngine;

public class Star : MonoBehaviour
{
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private Vector2 spawnArea = new Vector2(8f, 4f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) {
            return;
        }

        ScoreManager.Instance.AddScore(1);

        Vector3 newPosition = new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            Random.Range(-spawnArea.y, spawnArea.y),
            0f
        );

        Instantiate(starPrefab, newPosition, Quaternion.identity);

        Destroy(gameObject);
    }
}
