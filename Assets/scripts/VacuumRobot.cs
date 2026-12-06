using UnityEngine; 
 
public class VacuumRobot : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 100f;
    public float turnSmoothTime = 0.2f;
    
    public float reverseTimer = 0.3f;

    [Header("Raycast")]
    public float rayDistance = 1.4f;
    public float sideRayDistance = 0.7f;
    public float sideRayAngle = 45f;
    public LayerMask obstacleMask;

    [Header("Случайное поведение + навигация")]
    public float randomTurnMin = 1.5f;   
    public float randomTurnMax = 4f;     
    public float randomTurnAngle = 90f; 

    [Header("Уборка")]
    public float vacuumRadius = 0.6f;
    public LayerMask trashMask;
    public Transform trashContainer;

    [Header("Аудио")]
    public AudioSource moveAudioSource; 
    public AudioClip moveLoopClip; 

    private Rigidbody rb;
    private bool reversing = false; 
    private float currentTurn = 0f;
    private float turnVelocity = 0f;
    private float randomTurnTimer;
    private float targetYaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        ScheduleNextRandomTurn();

        if (moveAudioSource && moveLoopClip)
        {
            moveAudioSource.clip = moveLoopClip;
            moveAudioSource.loop = true;
            moveAudioSource.Play();
        }
    }

    void FixedUpdate()
    {
        DetectObstacles();
        Move();
        TryVacuum();
        UpdateRandomTurn();
    }

    //двиежние
    void Move()
    {
        //хаотичное движение
        Vector3 velocity = Vector3.zero;

        if (reversing)
        {
            velocity = -transform.forward * (moveSpeed * 0.5f);
            currentTurn = 0f;
        }
        else
        {
            velocity = transform.forward * moveSpeed;
        }
 
        velocity.y = rb.velocity.y; 
        rb.velocity = velocity;
 
        float yaw = Mathf.SmoothDampAngle(rb.rotation.eulerAngles.y, targetYaw, ref turnVelocity, turnSmoothTime);
        float avoidTurn = currentTurn * rotationSpeed * Time.fixedDeltaTime;
        yaw += avoidTurn;

        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));
    }

    // хаотичное движение
    void UpdateRandomTurn()
    {
        randomTurnTimer -= Time.fixedDeltaTime;

        if (randomTurnTimer <= 0f)
        {
                ScheduleNextRandomTurn();
                ApplyRandomTurn();
        }
    }

    void ScheduleNextRandomTurn()
    {
        randomTurnTimer = Random.Range(randomTurnMin, randomTurnMax);
    }

    void ApplyRandomTurn()
    {
        float delta = Random.Range (-randomTurnAngle,randomTurnAngle);

        if (reversing)
            delta = Random.Range(120f, 180f) * (Random.value > 0.5f ? 1f : -1f);

        targetYaw = rb.rotation.eulerAngles.y + delta;
        turnVelocity = 0f;
    }

    // Обнаружение препятствий
    void DetectObstacles()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        Vector3 forward = transform.forward;

    // Лучи
        bool frontHit = Physics.Raycast(origin, forward, rayDistance, obstacleMask);
        bool leftHit  = Physics.Raycast(origin, Quaternion.Euler(0, -sideRayAngle, 0) * forward, sideRayDistance, obstacleMask);
        bool rightHit = Physics.Raycast(origin, Quaternion.Euler(0,  sideRayAngle, 0) * forward, sideRayDistance, obstacleMask);

        Debug.DrawRay(origin, forward * rayDistance, frontHit ? Color.red : Color.green);
        Debug.DrawRay(origin, Quaternion.Euler(0, -sideRayAngle, 0) * forward * sideRayDistance, leftHit ? Color.yellow : Color.green);
        Debug.DrawRay(origin, Quaternion.Euler(0,  sideRayAngle, 0) * forward * sideRayDistance, rightHit ? Color.yellow : Color.green);
   
    //если впееди препятствие
        if (frontHit && !reversing)
        {
            reversing = true;
            reverseTimer = 0.3f; 

            float currentYaw = rb.rotation.eulerAngles.y;
            targetYaw = currentYaw + Random.Range(120f, 180f) * (Random.value > 0.5f ? 1f : -1f);
            turnVelocity = 0f;
        }
        else if (reversing)
        {
            reverseTimer -= Time.fixedDeltaTime;
            if (reverseTimer <= 0f) reversing = false;
        }
        else
        { 
            if (leftHit && !rightHit)  currentTurn = 1f;
            else if (rightHit && !leftHit) currentTurn = -1f;
            else currentTurn = 0f;
        }
    }
     
    // Всасывание мусора
    void TryVacuum()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, vacuumRadius, trashMask);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("trash"))
            { 
                if (trashContainer != null)
                    hit.transform.SetParent(trashContainer);

                Destroy(hit.gameObject, 0.1f);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, vacuumRadius);
    }
}