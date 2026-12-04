using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public int pipeCount = 4;
    public float spacing = 5f;
    public float startX = 9f;
    public float heightRange = 1f;

    void Start()
    {
        for (int i = 0; i < pipeCount; i++)
        {
            float randomY = Random.Range(-heightRange, heightRange);
            Vector3 pos = new Vector3(startX + i * spacing, randomY, 0f);

            GameObject pipe = Instantiate(pipePrefab, pos, Quaternion.identity);
            pipe.GetComponent<PipeMove>().Setup(spacing * pipeCount, heightRange);
        }
    }
}