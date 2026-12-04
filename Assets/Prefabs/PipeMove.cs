using UnityEngine;

public class PipeMove : MonoBehaviour
{
    public float speed = 2.5f;
    public float leftBound = -10f;

    private float respawnShift;
    private float heightRange;

    public void Setup(float shift, float range)
    {
        respawnShift = shift;
        heightRange = range;
    }

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < leftBound)
        {
            transform.position = new Vector3(
                transform.position.x + respawnShift,
                Random.Range(-heightRange, heightRange),
                0f);
        }
    }
}