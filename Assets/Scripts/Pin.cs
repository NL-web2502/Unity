using UnityEngine;

public class Pin : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Rigidbody rb;
    private bool isKnockedDown = false;
    private AudioSource pinAudio;  

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
        pinAudio = GetComponent<AudioSource>(); 
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.isBallThrown || isKnockedDown) 
            return;
 
        bool tilted = Vector3.Dot(transform.up, Vector3.up) < 0.7f;
        bool moved = Vector3.Distance(transform.position, startPosition) > 0.3f;

        if (tilted || moved)
        {
            isKnockedDown = true;
            
            GameManager.Instance.PinKnockedDown();
  
            if (pinAudio != null)
                pinAudio.Play();
        }
    }

    public void ResetPin()
    {
        rb.isKinematic = false; 
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
         
        transform.position = startPosition;
        transform.rotation = startRotation;
         
        rb.isKinematic = false; 
        
        isKnockedDown = false;
    }
}