using TMPro;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameoverText;
    [SerializeField] float startTime = 5f;

    float timeLeft;
    bool gameover = false;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        timeLeft = startTime;
    }

    private void Update()
    {
        if (gameover) return;

        StartTimer();

        if (timeLeft < 0)
        {
            PlayerGameOver();
        }
    }

    private void StartTimer()
    {
        timeLeft -= Time.deltaTime;
        timeText.text = timeLeft.ToString("F1");
    }

    void PlayerGameOver()
    {
        gameover = true;
        playerController.enabled = false;
        gameoverText.SetActive(true);
        Time.timeScale = 0.1f;
    }

    public bool GetGameOver
    {
        get
        {
            return gameover;   
        }

        set
        {
            gameover = value;
        }
    }

    // public bool GameOver => gameover;

    public void IncreseTime(float amount)
    {
        timeLeft += amount;
    }

    public void DecreseTime(float amount)
    {
        timeLeft -= amount;
    }

}
