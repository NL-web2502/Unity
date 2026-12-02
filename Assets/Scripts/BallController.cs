using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Бросок")]
    [SerializeField] private float launchForce = 25f;
    [SerializeField] private Vector3 launchDirection = new Vector3(0f, 0f, 1f);

    [Header("Движение перед броском")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float minX = -1.5f;
    [SerializeField] private float maxX = 1.5f;

    [Header("Эффекты")]
    [SerializeField] private GameObject hitEffectPrefab;

    private Rigidbody rb;
    private AudioSource ballAudio;
    private GameManager gameManager;
    private bool canLaunch = true;

    [Inject]
    private void Construct(GameManager injectedGameManager)
    {
        gameManager = injectedGameManager;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ballAudio = GetComponent<AudioSource>();
    }

    private void Start()
    {
        rb.isKinematic = true;
    }

    private void Update()
    {
        if (!canLaunch || (gameManager != null && gameManager.IsGameOver()))
            return;

        float moveInput = Input.GetAxisRaw("Horizontal");
        if (Mathf.Approximately(moveInput, 0f))
            return;

        Vector3 newPosition = transform.position
            + Vector3.right * moveInput * moveSpeed * Time.deltaTime;

        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        transform.position = newPosition;
    }

    private void OnMouseDown()
    {
        if (!canLaunch || gameManager == null || gameManager.IsGameOver())
            return;

        rb.isKinematic = false;
        rb.AddForce(launchDirection.normalized * launchForce, ForceMode.Impulse);
        canLaunch = false;

        if (ballAudio != null)
            ballAudio.Play();

        gameManager.OnBallThrown();
    }

     public void ResetForNewThrow()
    {
         if (rb == null)
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;
        rb.Sleep();

        if (ballAudio != null)
        ballAudio.Stop();

        canLaunch = true;
    }

    public void SetBallType(bool isHeavy)
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (isHeavy)
        {
            rb.mass = 8f;
            transform.localScale = Vector3.one * 1.2f;
        }
        else
        {
            rb.mass = 3f;
            transform.localScale = Vector3.one * 0.8f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Pin") || hitEffectPrefab == null)
            return;

        ContactPoint contact = collision.GetContact(0);
        GameObject effect = Instantiate(
            hitEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );
        Destroy(effect, 1f);
    }
}
