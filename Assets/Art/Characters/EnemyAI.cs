using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Linq;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Shoot,
        Retreat,
        Dash,
        Defeated,
        Wait
    }

    [SerializeField] protected int attackPower = 5;

    [Header("References")]
    [SerializeField] protected Transform player;
    [SerializeField] protected Transform projectileSpawnPoint;
    [SerializeField] protected GameObject fire;
    [SerializeField] protected ParticleSystem fireMuzzle;
    [SerializeField] protected Collider [] attackTriggers;
    protected TrailRenderer[] meleeRenderers;

    protected NavMeshAgent agent;
    protected Animator animator;
    [SerializeField] protected int sfxIndex = 3;
    
    [Header("Movement")]
    [SerializeField] protected float detectionRange = 500f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float rangedAttackRange = 4f;

    [SerializeField] protected float movementSpeed = 4f;
    [SerializeField] protected float rotationSpeed = 360f;

    [Header("Timing")]
    [SerializeField] protected float attackDuration = 1.0f;

    [Header("Back Jump")]
    [SerializeField] private float backJumpDistance = 6f;
    [SerializeField] private float backJumpHeight = 1.5f;
    [SerializeField] private float backJumpDuration = 0.5f;

    [Header("States")]
    protected EnemyState currentState = EnemyState.Idle;
    protected bool isBusy;
    [SerializeField] protected bool fallOnDefeat = false;

    [Header("Freeze Effect")]
    private Renderer[] renderers;
    private Renderer[] filteredRenderers;
    private Material[] originalMaterials;
    [SerializeField] private Material frozenMaterial;
    private bool isFrozen = false;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        agent.speed = movementSpeed;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        if (fireMuzzle != null)
            fireMuzzle.GetComponent<ParticleSystem>().Stop();

        // Find all Renderers excluding particle system
        renderers = GetComponentsInChildren<Renderer>(true);
        filteredRenderers = renderers
        .Where(r => r.GetComponent<ParticleSystem>() == null)
        .ToArray();
        originalMaterials = new Material[filteredRenderers.Length];

        int i = 0;
        foreach(Renderer rend in filteredRenderers)
        {
            originalMaterials[i] = rend.material;
            i++;
        }
    }

    protected void StopWhenPlayerBeaten()
    {
        if (player == null || player.gameObject.GetComponent<PlayerHealth>().currentHealth <= 0)
        {
            currentState = EnemyState.Idle;
            agent.speed = 0;
            agent.angularSpeed = 0;
        }
    }

    public void OnDeath()
    {
        if (this.gameObject.GetComponent<EnemyHealth>().currentHealth <= 0)
        {
            currentState = EnemyState.Defeated;
            isBusy = false;

            StopAllCoroutines();
            DisableAttackCollider(1);
            if (agent != null)
            {
                agent.speed = 0;
                agent.angularSpeed = 0;
                agent.enabled = false;
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null && fallOnDefeat)
            {
                rb.isKinematic = false; // Turn off Kinematic so forces apply
                rb.useGravity = true;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentState == EnemyState.Defeated && other.gameObject.layer == LayerMask.NameToLayer("Grass"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
            }
        }
    }

    protected void SetMovement(float speed)
    {
        animator.SetFloat("MovementSpeed", speed, 0f, Time.deltaTime);
    }

    protected IEnumerator BackJumpRoutine()
    {
        if (this.gameObject.GetComponent<EnemyHealth>().currentHealth <= 0)
                yield break;
        currentState = EnemyState.Retreat;

        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        SetMovement(0f);

        // Keep facing the player
        Vector3 directionToPlayer = player.position - transform.position;
        directionToPlayer.y = 0f;

        if (directionToPlayer.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(directionToPlayer);
        }

        // The direction opposite from the player
        Vector3 backwardDirection = -transform.forward;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + backwardDirection * backJumpDistance;

        float elapsedTime = 0f;

        animator.Play("Jump");
        fallOnDefeat = true;

        while (elapsedTime < backJumpDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / backJumpDuration;

            // Smooth horizontal movement
            Vector3 position = Vector3.Lerp(startPosition, endPosition, t);

            // Parabolic jump
            position.y += Mathf.Sin(t * Mathf.PI) * backJumpHeight;
            transform.position = position;

            yield return null;
        }

        transform.position = endPosition;

        agent.Warp(transform.position);
        currentState = EnemyState.Chase;
        fallOnDefeat = false;

        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = false;
    }

    public int GetAttackPower()
    {
        return attackPower;
    }

    public void EnableAttackCollider(int move)
    {
        AudioManager.audioManager.PlaySFX(sfxIndex);
        attackTriggers[move-1].GetComponent<Collider>().enabled = true;
    }

    public void DisableAttackCollider(int move)
    {
        attackTriggers[move-1].GetComponent<Collider>().enabled = false;
    }

    public void Freeze(float time)
    {
        // No change if already frozen
        if (isFrozen) return;

        foreach (Renderer renderer in filteredRenderers)
        {
            renderer.material = frozenMaterial;
        }
        
        this.enabled = false;
        agent.velocity = Vector3.zero;
        agent.speed = 0;
        agent.isStopped = true;
        animator.enabled = false;
        isFrozen = true;
        StopAllCoroutines();
        StartCoroutine(UnfreezeEnemyCoroutine(time));
        
    }
    private IEnumerator UnfreezeEnemyCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
        if (isFrozen)
        {
            Unfreeze();
        }
    }

    public void Unfreeze()
    {
        isFrozen = false;
        this.enabled = true;
        agent.speed = movementSpeed;
        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = false;
        animator.enabled = true;
        currentState = EnemyState.Chase;

        AudioManager.audioManager.PlaySFX(7);
        int i = 0;
        foreach (Renderer rend in filteredRenderers)
        {
            rend.material = originalMaterials[i];
            i++;
        }
        isBusy = false;
    }

    public bool IsFrozen()
    {
        return isFrozen;
    }

}
