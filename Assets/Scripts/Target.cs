using UnityEngine;

public class Target : MonoBehaviour
{
    public int score = 0;
    public float minSize = 1f;
    public float maxSize = 2f;
    public float moveSpeed = 1f;
    public float moveRange = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (score >= 5 && score < 10)
        {
            float move = Mathf.Sin(Time.time * moveSpeed) * moveRange;
            transform.position = startPos + new Vector3(move, 0, 0);
        }
    }

    public void AddPoint()
    {
        if (score < 10)
        { 
            score++;

            Debug.Log("Score: " + score);

            UpdateDifficulty();

            GameManager.instance.AddPoint();
        }
    }

    void UpdateDifficulty()
    {
        if (score <= 10)
        {
            if (score >= 5)
            {
                moveSpeed = 1f + (score - 5) * 0.5f;
            }
            else
            {
                float t = Mathf.Clamp01(score / 4f);
                float targetXZ = Mathf.Lerp(2f, 1f, t);

                transform.localScale = new Vector3(targetXZ, 0.01f, targetXZ);
            }
        }
    }
}
