using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Ссылки на объекты")]
    public Transform ballSpawnPoint;
    public GameObject ball;
    public List<Pin> pins = new List<Pin>();
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI frameText;
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI pinsText;

    [Header("Настройки")]
    public float ballStopThreshold = 0.15f;
    public float stopDelay = 1.5f;
    public float maxThrowTime = 8f;  
 
    private int[] rolls = new int[21]; 
    private int currentRoll = 0;     
    private int currentFrame = 1;   
    private int pinsDownThisRoll = 0;   
    private int pinsStandingAtRollStart = 10; 

    private Vector3 ballStartPosition;
    private Quaternion ballStartRotation;
    private Rigidbody ballRb;
    private BallController ballController;

    private float stopTimer = 0f;
    private float throwTimer = 0f;  
    private bool waitingForStop = false;
    private bool gameOver = false;
    public bool isBallThrown = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (ballSpawnPoint != null)
            ballStartPosition = ballSpawnPoint.position;
        else
            ballStartPosition = ball.transform.position;

        ballStartRotation = ball.transform.rotation;
        ballRb = ball.GetComponent<Rigidbody>();
        ballController = ball.GetComponent<BallController>();

        ResetFrame(true);
        UpdateUI();
    }

    void Update()
    { 
        if (waitingForStop && !gameOver)
        { 
            if (ballRb.velocity.magnitude < ballStopThreshold &&
                ballRb.angularVelocity.magnitude < ballStopThreshold)
            {
                stopTimer += Time.deltaTime;
                if (stopTimer >= stopDelay)
                {
                    waitingForStop = false;
                    stopTimer = 0f;
                    throwTimer = 0f;
                    OnBallStopped();
                }
            }
            else
            {
                stopTimer = 0f;
            }
 
            throwTimer += Time.deltaTime;
            if (throwTimer > maxThrowTime) 
            {
                Debug.Log("Принудительный сброс.");
                waitingForStop = false;
                throwTimer = 0f;
                OnBallStopped(); 
            }
        }
    }
 
    public void OnBallThrown()
    {
        isBallThrown = true;
        waitingForStop = true;
        stopTimer = 0f;
        throwTimer = 0f;
    }
 
    public void PinKnockedDown()
    {
        pinsDownThisRoll++;
        UpdateUI();
    }
 
    private void OnBallStopped()
    {
        if (gameOver) return;

        rolls[currentRoll] = pinsDownThisRoll;
        currentRoll++;

        int pinsLeft = pinsStandingAtRollStart - pinsDownThisRoll;
 
        if (currentFrame < 10)
        {
            if (pinsStandingAtRollStart == 10 && pinsDownThisRoll == 10)
            { 
                ShowMessage("STRIKE!");
                NextFrame();
            }
            else if (pinsLeft == 0)
            { 
                ShowMessage("SPARE!");
                NextFrame();
            }
            else if (pinsStandingAtRollStart == 10)
            { 
                pinsStandingAtRollStart = pinsLeft;
                ResetBall();
            }
            else
            { 
                NextFrame();
            }
        } 
        else
        {
            HandleTenthFrame();
        }

        UpdateUI();
        CheckGameOver();
    }

    private void HandleTenthFrame()
    {
        int rollIndexInFrame = currentRoll - GetTenthFrameStartIndex();
 
        if (rollIndexInFrame == 1)
        {
            if (pinsDownThisRoll == 10)
            {
                ShowMessage("STRIKE! 🎳"); 
                NextFrame();
                pinsStandingAtRollStart = 10;
            }
            else
            {
                pinsStandingAtRollStart = 10 - pinsDownThisRoll;
                ResetBall();
            }
        }
        else if (rollIndexInFrame == 2)
        {
            int firstRoll = rolls[GetTenthFrameStartIndex()];

            if (firstRoll == 10)
            { 
                if (pinsDownThisRoll == 10)
                {
                    ShowMessage("STRIKE!");
                    NextFrame();
                    pinsStandingAtRollStart = 10;
                }
                else
                {
                    pinsStandingAtRollStart = 10 - pinsDownThisRoll;
                    ResetBall();
                }
            }
            else if (firstRoll + pinsDownThisRoll == 10)
            { 
                ShowMessage("SPARE!");
                ResetAllPins();
                pinsStandingAtRollStart = 10;
            }
            else
            { 
                NextFrame();
            }
        } 
        else if (rollIndexInFrame == 3)
        {
            ShowMessage("Бонусный бросок!");
            gameOver = true;
        }
    }

    private int GetTenthFrameStartIndex()
    { 
        int frame = 1;
        int index = 0;
        while (frame < 10 && index < 21)
        {
            if (rolls[index] == 10)
                index += 1;  
            else
                index += 2;  
            frame++;
        }
        return index;
    }

    private void NextFrame()
    {
        currentFrame++;
        pinsStandingAtRollStart = 10;
        ResetAllPins();
        ResetBall();
        UpdateUI();
    }
 
    public int CalculateScore()
    {
        int score = 0;
        int rollIndex = 0;

        for (int frame = 0; frame < 10; frame++)
        {
            if (rollIndex >= rolls.Length) break;

            if (rolls[rollIndex] == 10)
            { 
                if (rollIndex + 2 < rolls.Length)
                    score += 10 + rolls[rollIndex + 1] + rolls[rollIndex + 2];
                rollIndex += 1;
            }
            else if (rollIndex + 1 < rolls.Length &&
                     rolls[rollIndex] + rolls[rollIndex + 1] == 10)
            { 
                if (rollIndex + 2 < rolls.Length)
                    score += 10 + rolls[rollIndex + 2];
                rollIndex += 2;
            }
            else
            { 
                if (rollIndex + 1 < rolls.Length)
                    score += rolls[rollIndex] + rolls[rollIndex + 1];
                rollIndex += 2;
            }
        }
        return score;
    }
  
    public void ResetBall()
    {
        isBallThrown = false; 

        if (ballRb != null)
        {
            ballRb.isKinematic = false;  
            ballRb.velocity = Vector3.zero;
            ballRb.angularVelocity = Vector3.zero;
            ballRb.isKinematic = true;  
        }
        
        ball.transform.position = ballStartPosition;
        ball.transform.rotation = ballStartRotation;
        pinsDownThisRoll = 0;
        
        if (ballController != null)
            ballController.ResetForNewThrow();
    }

    private void ResetAllPins()
    {
        foreach (Pin pin in pins)
           {
            pin.gameObject.SetActive(true); 
            pin.ResetPin();
        }
        pinsDownThisRoll = 0;
    }

    public void ResetFrame(bool fullReset)
    {
        ResetAllPins();
        ResetBall();
        if (fullReset)
        {
            rolls = new int[21];
            currentRoll = 0;
            currentFrame = 1;
            pinsStandingAtRollStart = 10;
            gameOver = false;
        }
        UpdateUI();
    }
 
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Счёт: {CalculateScore()}";
        if (frameText != null)
            frameText.text = $"Фрейм: {Mathf.Min(currentFrame, 10)}/10 | Бросок: {pinsDownThisRoll}";
        if (pinsText != null)
            pinsText.text = $"Сбито: {pinsDownThisRoll}"; 
    }

    private void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            CancelInvoke(nameof(ClearMessage));
            Invoke(nameof(ClearMessage), 2f);
        }
    }

    private void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
    }

    private void CheckGameOver()
    {
        if (gameOver)
        {
            int finalScore = CalculateScore();
            if (messageText != null)
                messageText.text = $"ИГРА ОКОНЧЕНА! Счёт: {finalScore}\nНажмите R для новой игры";
        }
    }

    void LateUpdate()
    { 
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
 
        if (!gameOver && Input.GetKeyDown(KeyCode.R) && isBallThrown)
        {
            waitingForStop = false;
            throwTimer = 0f;
            ResetBall();
        }
    }

    public bool IsGameOver()
    {
        return gameOver; 
    }
}