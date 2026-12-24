using TMPro;
using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    [SerializeField] TMP_Text tScore;
    public int nScore { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        nScore = 0;
        SetScoreTxt();
    }

    private void SetScoreTxt()
    {
        if (tScore == null) return;
        tScore.text = nScore.ToString();
    }

    public void Add(int score)
    {
        if (GameManager.Instance.GetGameOver)
        {
            return;
        }
        nScore += score;
        SetScoreTxt();
    }
    public void Sub(int score)
    {
        if (GameManager.Instance.GetGameOver)
        {
            return;
        }
        nScore -= score;
        SetScoreTxt();
    }

    public void Reset()
    {
        nScore = 0;
    }
}
