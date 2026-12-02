using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Pin : MonoBehaviour
{
    [Header("Определение сбитой кегли")]
    [SerializeField] private float tiltThreshold = 0.7f;
    [SerializeField] private float moveThreshold = 0.3f;

    [Header("Физика")]
    [SerializeField] private float fallenPinAngularDrag = 2f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Rigidbody rb;
    private GameManager gameManager;

    [Inject]
    private void Construct(GameManager injectedGameManager)
    {
      gameManager = injectedGameManager;
    }
    
    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        rb = GetComponent<Rigidbody>();
        rb.angularDrag = fallenPinAngularDrag;
    }

    public bool IsDown()
    {
        bool tilted = Vector3.Dot(transform.up, Vector3.up) < tiltThreshold;
        bool moved = Vector3.Distance(transform.position, startPosition) > moveThreshold;
        return tilted || moved;
    }

    public bool IsSettled(float velocityThreshold)
    {
        if (rb == null || rb.IsSleeping())
            return true;

        float thresholdSquared = velocityThreshold * velocityThreshold;
        return rb.velocity.sqrMagnitude < thresholdSquared
            && rb.angularVelocity.sqrMagnitude < thresholdSquared;
    }

    public void ResetPin()
    { 
         rb.isKinematic = false;
 
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

     
        rb.isKinematic = true;

   
         transform.position = startPosition;
        transform.rotation = startRotation;

    
        rb.isKinematic = false;
         rb.Sleep();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (gameManager == null || !gameManager.IsBallThrown())
        return;

         gameManager.PlayPinFallSound();
    }
}
