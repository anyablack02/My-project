using UnityEngine;
using TMPro;
using DG.Tweening;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private int score;
    private bool gameOver;

    void Start()
    {
        UpdateText();
    }

    void OnEnable()
    {
        GameEvents.OnPointScored += AddPoint;
        GameEvents.OnPlayerDied += StopScoring;
    }

    void OnDisable()
    {
        GameEvents.OnPointScored -= AddPoint;
        GameEvents.OnPlayerDied -= StopScoring;
    }

    private void AddPoint()
    {
        if (gameOver) return;

        score++;
        UpdateText();

        
        scoreText.transform.DOKill(true);
        scoreText.transform.localScale = Vector3.one;
        scoreText.transform.DOPunchScale(Vector3.one * 0.3f, 0.2f);
    }

    private void StopScoring()
    {
        gameOver = true;
    }

    private void UpdateText()
    {
        scoreText.text = score.ToString("D3");
    }
}