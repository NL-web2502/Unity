using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [SerializeField] private float launchForce = 25f;  
    [SerializeField] private Vector3 launchDirection = new Vector3(0, 0, 1);  

    [SerializeField] private float moveSpeed = 8f; 
    [SerializeField] private float minX = -1.5f;   
    [SerializeField] private float maxX = 1.5f;     
    
    private Rigidbody rb;
    private bool canLaunch = true;
    private Vector3 startPosition;
    private AudioSource ballAudio;

    public GameObject hitEffectPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; 
        startPosition = transform.position;
        ballAudio = GetComponent<AudioSource>(); // Ищем аудио на мяче
    }

    void Update()
    { 
        if (canLaunch && GameManager.Instance != null && !GameManager.Instance.IsGameOver())
        {
            float moveInput = Input.GetAxisRaw("Horizontal"); 
            
            if (moveInput != 0)
            {
                Debug.Log("Движение: " + moveInput);
                Vector3 newPos = transform.position + Vector3.right * moveInput * moveSpeed * Time.deltaTime;
                newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
                transform.position = newPos; 
            }
        }
    }

    void OnMouseDown()
    {
        if (!canLaunch) return;

        rb.isKinematic = false;  
        rb.AddForce(launchDirection.normalized * launchForce, ForceMode.Impulse);  
        canLaunch = false;

        // ИГРАЕМ ЗВУК БРОСКА ЗДЕСЬ
        if (ballAudio != null)
            ballAudio.Play();

        if (GameManager.Instance != null)
            GameManager.Instance.OnBallThrown();
    }

    public void ResetForNewThrow()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false; 
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        
        canLaunch = true;
    }

    public void SetBallType(bool isHeavy)
    {
        if (isHeavy)
        {
            rb.mass = 8f;  
            transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);  
        }
        else
        {
            rb.mass = 3f; 
            transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);  
        }
    }

    void OnCollisionEnter(Collision collision)
    { 
        if (collision.gameObject.CompareTag("Pin") && hitEffectPrefab != null)
        { 
            ContactPoint contact = collision.contacts[0];
            GameObject effect = Instantiate(hitEffectPrefab, contact.point, Quaternion.LookRotation(contact.normal));
            Destroy(effect, 1f);  
        }
    }
}