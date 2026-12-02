using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Header("Ссылки на игровые объекты")]
    [SerializeField] private Transform ballSpawnPoint;
    [SerializeField] private GameObject ball;
    [SerializeField] private List<Pin> pins = new List<Pin>();

    [Header("Звук падения кеглей")]
    [SerializeField] private AudioSource pinFallAudio;

    [Header("Ожидание остановки")]
    [SerializeField] private float ballStopThreshold = 0.15f;
    [SerializeField] private float pinStopThreshold = 0.15f;
    [SerializeField] private float stopDelay = 1.5f;
    [SerializeField] private float maxThrowTime = 8f;

    private BowlingScore bowlingScore;
    private BowlingHUD hud;

    private Rigidbody ballRb;
    private BallController ballController;
    private Vector3 ballStartPosition;
    private Quaternion ballStartRotation;

    private int currentFrame = 1;
    private int rollsInFrame = 0;
    private int pinsDownThisRoll = 0;
    private int pinsStandingAtRollStart = 10;

    private float stopTimer;
    private float throwTimer;
    private bool waitingForStop;
    private bool gameOver;
    private bool isBallThrown;
    private bool pinFallSoundPlayed;

    [Inject]
    private void Construct(BowlingScore injectedScore, BowlingHUD injectedHUD)
    {
        bowlingScore = injectedScore;
        hud = injectedHUD;
    }

    private void Start()
    {
        if (ball == null)
        {
            Debug.LogError("GameManager: назначьте объект Ball в Inspector.", this);
            enabled = false;
            return;
        }

        ballStartPosition = ballSpawnPoint != null
            ? ballSpawnPoint.position
            : ball.transform.position;

        ballStartRotation = ball.transform.rotation;
        ballRb = ball.GetComponent<Rigidbody>();
        ballController = ball.GetComponent<BallController>();

        ResetGame();
    }

    private void Update()
    {
        if (!waitingForStop || gameOver)
            return;

        throwTimer += Time.deltaTime;

        if (throwTimer >= maxThrowTime)
        {
            Debug.LogWarning("Истекло максимальное время ожидания остановки. Бросок завершён.");
            FinishThrow();
            return;
        }

        if (AreBallAndPinsSettled())
        {
            stopTimer += Time.deltaTime;
            if (stopTimer >= stopDelay)
                FinishThrow();
        }
        else
        {
            stopTimer = 0f;
        }
    }

    public void OnBallThrown()
    {
        if (gameOver || waitingForStop)
            return;

        pinFallSoundPlayed = false;

        isBallThrown = true;
        waitingForStop = true;
        stopTimer = 0f;
        throwTimer = 0f;
    }

    public void SelectLightBall()
    {
        if (gameOver || waitingForStop || ballController == null)
        return;

         ballController.SetBallType(false);
    }

    public void SelectHeavyBall()
    {
         if (gameOver || waitingForStop || ballController == null)
        return;

        ballController.SetBallType(true);
    }

    private bool AreBallAndPinsSettled()
    {
        if (ballRb != null && !IsBodySettled(ballRb, ballStopThreshold))
            return false;

        foreach (Pin pin in pins)
        {
            if (pin != null && !pin.IsSettled(pinStopThreshold))
                return false;
        }

        return true;
    }

    private bool IsBodySettled(Rigidbody body, float threshold)
    {
        if (body.IsSleeping())
            return true;

        float thresholdSquared = threshold * threshold;
        return body.velocity.sqrMagnitude < thresholdSquared
            && body.angularVelocity.sqrMagnitude < thresholdSquared;
    }

    public bool IsBallThrown()
    {
         return isBallThrown;
    }

    public void PlayPinFallSound()
    {
         if (pinFallSoundPlayed || pinFallAudio == null)
        return;

        pinFallSoundPlayed = true;
        pinFallAudio.Play();
    }

    private void FinishThrow()
    {
        if (!waitingForStop || gameOver)
            return;

        waitingForStop = false;
        stopTimer = 0f;
        throwTimer = 0f;

        int totalDownPins = CountDownPins();
        int alreadyDownPins = 10 - pinsStandingAtRollStart;
        pinsDownThisRoll = Mathf.Clamp(
            totalDownPins - alreadyDownPins,
            0,
            pinsStandingAtRollStart
        );

        ProcessCompletedRoll();
    }

    private int CountDownPins()
    {
        int count = 0;
        foreach (Pin pin in pins)
        {
            if (pin != null && pin.IsDown())
                count++;
        }
        return count;
    }

    private void ProcessCompletedRoll()
    {
        if (gameOver)
            return;

        bowlingScore.AddRoll(pinsDownThisRoll);
        rollsInFrame++;

        if (currentFrame < 10)
        {
            if (rollsInFrame == 1 && pinsDownThisRoll == 10)
            {
                hud.ShowMessage("STRIKE!");
                AdvanceFrame();
            }
            else if (rollsInFrame == 2 || pinsDownThisRoll == pinsStandingAtRollStart)
            {
                if (pinsDownThisRoll == pinsStandingAtRollStart)
                    hud.ShowMessage("SPARE!");

                AdvanceFrame();
            }
            else
            {
                pinsStandingAtRollStart -= pinsDownThisRoll;
                ResetBallForNextRoll();
            }
        }
        else
        {
            ProcessTenthFrame();
        }

        UpdateHUD();

        if (gameOver)
            hud.ShowGameOver(bowlingScore.Total());
    }

    private void ProcessTenthFrame()
    {
        int tenthStart = bowlingScore.GetTenthFrameStartIndex();

        if (rollsInFrame == 1)
        {
            if (pinsDownThisRoll == 10)
            {
                hud.ShowMessage("STRIKE!");
                pinsStandingAtRollStart = 10;
                ResetAllPins();
            }
            else
            {
                pinsStandingAtRollStart = 10 - pinsDownThisRoll;
            }

            ResetBallForNextRoll();
            return;
        }

        if (rollsInFrame == 2)
        {
            int firstRoll = bowlingScore.GetRoll(tenthStart);

            if (firstRoll == 10)
            {
                if (pinsDownThisRoll == 10)
                {
                    hud.ShowMessage("STRIKE!");
                    pinsStandingAtRollStart = 10;
                    ResetAllPins();
                }
                else
                {
                    pinsStandingAtRollStart -= pinsDownThisRoll;
                }

                ResetBallForNextRoll();
                return;
            }

            if (firstRoll + pinsDownThisRoll == 10)
            {
                hud.ShowMessage("SPARE!");
                pinsStandingAtRollStart = 10;
                ResetAllPins();
                ResetBallForNextRoll();
                return;
            }

            EndGame();
            return;
        }

        EndGame();
    }

    private void AdvanceFrame()
    {
        currentFrame++;
        rollsInFrame = 0;
        pinsStandingAtRollStart = 10;
        ResetAllPins();
        ResetBallForNextRoll();
    }

    private void ResetBallForNextRoll()
    {
        isBallThrown = false;

        if (ball != null)
        {
            ball.transform.position = ballStartPosition;
            ball.transform.rotation = ballStartRotation;
        }

        if (ballController != null)
            ballController.ResetForNewThrow();
        
        else if (ballRb != null)
        {
             ballRb.isKinematic = false;
             ballRb.velocity = Vector3.zero;
             ballRb.angularVelocity = Vector3.zero;
             ballRb.isKinematic = true;
             ballRb.Sleep();
        }

        pinsDownThisRoll = 0;
    }

    private void ResetAllPins()
    {
        foreach (Pin pin in pins)
        {
            if (pin != null)
            {
                pin.gameObject.SetActive(true);
                pin.ResetPin();
            }
        }
    }

    private void EndGame()
    {
        gameOver = true;
        waitingForStop = false;
    }

    private void UpdateHUD()
    {
        if (hud == null)
            return;

        hud.UpdateHUD(
            bowlingScore.Total(),
            currentFrame,
            GetCurrentRollNumber(),
            pinsDownThisRoll
        );
    }

    private int GetCurrentRollNumber()
    {
        if (currentFrame > 10)
            return 0;

        return Mathf.Clamp(rollsInFrame + 1, 1, currentFrame == 10 ? 3 : 2);
    }

    public void ResetGame()
    {
        bowlingScore.Reset();
        currentFrame = 1;
        rollsInFrame = 0;
        pinsDownThisRoll = 0;
        pinsStandingAtRollStart = 10;
        stopTimer = 0f;
        throwTimer = 0f;
        waitingForStop = false;
        gameOver = false;
        isBallThrown = false;

        ResetAllPins();
        ResetBallForNextRoll();

        if (pinFallAudio != null)
            pinFallAudio.Stop();

        if (hud != null)
        {
            hud.ClearMessage();
            UpdateHUD();
        }
    }

    private void LateUpdate()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (!gameOver && isBallThrown && Input.GetKeyDown(KeyCode.R))
        {
            waitingForStop = false;
            ResetGame();
        }
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void ReturnBall()
    { 
         if (gameOver)
        return;
 
        waitingForStop = false;
        stopTimer = 0f;
        throwTimer = 0f;
        isBallThrown = false;
 
        pinsStandingAtRollStart = Mathf.Clamp
        (
            10 - CountDownPins(),
            0,
            10
        );
 
    ResetBallForNextRoll();
 
    if (hud != null)
        UpdateHUD();

    Debug.Log("Мяч возвращён на исходную позицию. Счёт сохранён.");
    }
}
