using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using System.Linq;
using NUnit.Framework;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement playerMovement;
    public PlayerShooter shotMuzzle;
    private Animator animator;
    private CharacterController controller;

    [Header("Movement")]
    private float moveSpeed = 0f;
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    private bool isRunning = false;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private bool canMove = true;

    [Header("Ground Test")]    
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private float GroundedOffset = 0.25f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool isGrounded = true;


    [Header("Jumping Settings")]
    private float gravity = -9.81f;     // Gravity constant
    private float jumpHeight = 5f;    
    private float jumpHoldTime = 0f;    // Time the jump button has been held


    [Header("Camera Settings")]
    public Transform cam;
    float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;
    public CinemachineCamera freeLookCamera;  // Reference to the FreeLook Camera
    public MultiAimConstraint aimConstraint;
    public Transform lookTarget;

    [Header("Target Lock-On")]
    [SerializeField] private float lockOnRange = 15f;
    [SerializeField] private LayerMask lockOnLayers;

    private Transform lockedTarget;
    private Transform originalFreeLookTarget;
    private bool isLockedOn = false;

    [Header("Attacks")]
    public GameObject [] attackTriggers;
    private TrailRenderer[] meleeRenderers;

    [Header("Dodging")]
    [SerializeField] private float dodgeDistance = 5f;
    [SerializeField] private float dodgeDuration = 1f;

    [Header("Player Input")]
    private InputAction m_jumpAction;
    private InputAction m_sprintAction;
    private InputAction m_shootAction;
    private InputAction m_aimAction;
    private InputAction m_talkAction;
    private InputAction m_attackAction;
    private InputAction m_specialAttackAction;
    private InputAction m_switchAction;


    [Header("Freeze Effect")]
    private Renderer[] renderers;
    private Renderer[] filteredRenderers;
    private Material[] originalMaterials;
    [SerializeField] private Material frozenMaterial;
    private bool isFrozen = false;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (PlayerMovement.playerMovement != null)
        {
            Destroy(this.gameObject);
            return;
        }
        playerMovement = this;
        DontDestroyOnLoad(this);

        animator = GetComponent<Animator>();
        animator.SetFloat("MovementSpeed", 0f);
        originalFreeLookTarget = freeLookCamera.LookAt;
        
        m_jumpAction = InputSystem.actions.FindAction("Jump");
        m_sprintAction = InputSystem.actions.FindAction("Sprint");
        m_shootAction = InputSystem.actions.FindAction("Shoot");
        m_aimAction = InputSystem.actions.FindAction("Aim");
        m_talkAction = InputSystem.actions.FindAction("Talk");
        m_attackAction= InputSystem.actions.FindAction("Attack");
        m_specialAttackAction = InputSystem.actions.FindAction("SpecialAttack");
        m_switchAction= InputSystem.actions.FindAction("Switch");

        meleeRenderers = GetComponentsInChildren<TrailRenderer>(true);
        foreach (TrailRenderer rend in meleeRenderers)
        {
            rend.enabled = false;
        }

        // Find all Renderers excluding particle system
        renderers = GetComponentsInChildren<Renderer>(true);
        filteredRenderers = renderers.Where(r => r.GetComponent<ParticleSystem>() == null).ToArray();
        originalMaterials = new Material[filteredRenderers.Length];

        int i = 0;
        foreach(Renderer rend in filteredRenderers)
        {
            originalMaterials[i] = rend.material;
            i++;
        }

    }

    void OnDrawGizmosSelected()
    {
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(spherePosition, groundCheckRadius);
    }

    void Update() // Update is called once per frame
    {
        if (!this.gameObject.GetComponent<PlayerHealth>().isDefeated && canMove)
        {
            if (m_shootAction.WasPressedThisFrame() && shotMuzzle.CheckEnergyPoints()) // Shoot Fireball
                animator.Play("Shoot");
            
            else if (m_attackAction.WasPressedThisFrame() && !animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")) // Melee Attack
                animator.Play("Attack");
            
            if (m_switchAction.WasPressedThisFrame()) // Switch Projectile
                Switch();

            if (m_specialAttackAction.WasPressedThisFrame() && !UIHandler.handler.isUsingSpecial && UIHandler.handler.CheckSpecialPoints(10)) // Unleash Special Attack
            {
                UIHandler.handler.SetPanelActive();
            }
            if (UIHandler.handler.IsPanelActive() && !UIHandler.handler.isUsingSpecial)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1))
                    UseSpecial(1);
                else if (Input.GetKeyDown(KeyCode.Alpha2))
                    UseSpecial(2);
                else if (Input.GetKeyDown(KeyCode.Alpha3))
                    UseSpecial(3);
            }
            
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
            isGrounded = Physics.CheckSphere(spherePosition, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore); // Update Grounded

            if (m_aimAction.WasPressedThisFrame())
            {
                if (isLockedOn)
                    UnlockTarget();
                else
                    LockOnTarget();
            }
            if (!isLockedOn)
            {
                Move();
                Jump(); 
            }
            else 
            {
                AimAtLockedTarget();
                FaceLockedTarget();
                MoveAim();
                // Check whether the current enemy has been defeated.
                if (lockedTarget == null || IsTargetDefeated(lockedTarget))
                {
                    SwitchToNextTarget();
                }
                if (IsMoving())
                    Dodge();
                else
                    Jump();
            }
        }
        
        Fall(); 
        Land();
        if (isGrounded) // Speed does not change when midair
        {
            if (isRunning) // Adjust speed when walking or running
                moveSpeed = runSpeed;
            else
                moveSpeed = walkSpeed;
        }
        OnSlopeSliding(); // Interact or Slide on steep surfaces
        AnimatePlayerMotion();
    }

    private void Move() // Move the player by changing position and/or angle
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        moveDirection = new Vector3(moveX, 0, moveZ).normalized;

        if (IsMoving())
        {
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDirectionAngle = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            MoveOnSlope(moveDirectionAngle);
            Run();
        }
    }

    private void MoveOnSlope(Vector3 moveDirectionAngle)
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f, groundLayer)) // Go up and down the slope
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
            Vector3 slopeDirection = Vector3.ProjectOnPlane(moveDirectionAngle, hit.normal).normalized;
            controller.Move(slopeDirection.normalized * moveSpeed * Time.deltaTime);
        }
        else
            controller.Move(moveDirectionAngle.normalized * moveSpeed * Time.deltaTime);
    }

    private void OnSlopeSliding()
    {
        float slideSpeed = 4f;
        RaycastHit hit;
        float rayLength = (controller.height / 2f) + 0.2f;

        if (Physics.SphereCast(transform.position, controller.radius, Vector3.down, out hit, rayLength, groundLayer))
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
            //Debug.Log("Slope Angle: " + slopeAngle);
            if (slopeAngle > controller.slopeLimit)
            {
                Vector3 slopeRight = Vector3.Cross(hit.normal, Vector3.up);
                Vector3 slideDirection = Vector3.Cross(slopeRight, hit.normal);
                controller.Move(-slideDirection.normalized * slideSpeed * Time.deltaTime);
            }
        }
    }

    void Run()
    {   
        if (m_sprintAction.IsPressed())
            isRunning = true;
        else
            isRunning = false;
    }

    void Jump()
    {
        if (isGrounded)
        {
            if (velocity.y < 0)
                velocity.y = -2f;
            
            if (m_jumpAction.WasPressedThisFrame()) // GetButtonDown
            {
                animator.Play("Jump");
                velocity.y = jumpHeight;
                jumpHoldTime = 0.2f;
            }
        }
        
        if (m_jumpAction.IsPressed() && jumpHoldTime > 0) // GetButton
        {      
            velocity.y += 4f * jumpHeight * Time.deltaTime;
            jumpHoldTime -= Time.deltaTime;
        }
    }

    void Fall()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Land()
    {
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Jump"))
                animator.Play("Land");
        }
    }

    void Dodge()
    {
        if(!isGrounded) return;

        if (IsMoving())
        {
            if (m_jumpAction.WasPressedThisFrame() && Input.GetAxisRaw("Vertical") > 0)
            {
                animator.Play("Dodge");
                StartCoroutine(Dodge(transform.forward)); // front
            }
            if (m_jumpAction.WasPressedThisFrame() && Input.GetAxisRaw("Vertical") < 0)
            {
                animator.Play("Dodge");
                StartCoroutine(Dodge(-transform.forward)); // back
            }
            if (m_jumpAction.WasPressedThisFrame() && Input.GetAxisRaw("Horizontal") < 0)
            {
                StartCoroutine(Dodge(-transform.right)); // Left
                animator.Play("Dodge");
            }
            if (m_jumpAction.WasPressedThisFrame()  && Input.GetAxisRaw("Horizontal") > 0)
            {
                StartCoroutine(Dodge(transform.right)); // Right
                animator.Play("Dodge");
            }
        }
    }

    private IEnumerator Dodge(Vector3 direction)
    {
        float elapsedTime = 0f;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + direction * dodgeDistance;

        while (elapsedTime < dodgeDuration)
        {
            float t = elapsedTime / dodgeDuration;
            Vector3 nextPosition = Vector3.Lerp(startPosition, targetPosition, elapsedTime / dodgeDuration);
            nextPosition.y += Mathf.Sin(t * Mathf.PI) * (jumpHeight/4f);
            controller.Move(nextPosition - transform.position);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        controller.Move(targetPosition - transform.position);
        animator.Play("Land");
    }

    private void AnimatePlayerMotion()
    {
        if (!isGrounded) return;

        if (!IsMoving())
            SetLocomotive(0f);
        else if ((IsMoving() && !isRunning) || isLockedOn)
            SetLocomotive(0.5f);
        else
            SetLocomotive(1f);
    }

    public void SetLocomotive(float magnitude)
    {
        animator.SetFloat("MovementSpeed", magnitude, .2f, Time.deltaTime);
    }

    private IEnumerator SmoothlyResetLookTargetPosition()
    {
        Vector3 initialPosition = lookTarget.transform.localPosition;
        Vector3 targetPosition = new Vector3(0f, 0.35f, 5f);
        float duration = 0.5f;
        float timeElapsed = 0f;

        // Smooth transition using Lerp
        while (timeElapsed < duration)
        {
            lookTarget.transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;  // Wait for the next frame
        }
        lookTarget.transform.localPosition = targetPosition; // Final position is exactly the target position
    }

    private void MoveAim()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Get the camera's forward and right directions
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;

        // Flatten the forward direction (ignore the Y component)
        cameraForward.y = 0;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();
        moveDirection = (cameraForward * moveZ + cameraRight * moveX).normalized;

        if (IsMoving())
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
        
    }

    private bool IsTargetDefeated(Transform target)
    {
        if (target == null)
            return true;

        EnemyHealth targetHealth = target.GetComponentInChildren<EnemyHealth>();
        return targetHealth == null || targetHealth.CheckCurrentHealth();
    }

    private Transform FindNearestValidTarget()
    {
        Collider[] targets = Physics.OverlapSphere(
            transform.position,
            lockOnRange,
            lockOnLayers,
            QueryTriggerInteraction.Collide
        );

        Transform nearestTarget = null;
        float nearestDistance = lockOnRange;

        foreach (Collider target in targets)
        {
            Transform targetRoot = target.transform.root;

            // Ignore Rex.
            if (targetRoot == transform.root)
                continue;

            // Check whether this target has EnemyHealth.
            EnemyHealth targetHealth =
                targetRoot.GetComponentInChildren<EnemyHealth>();

            // Ignore defeated enemies, but allow objects without EnemyHealth.
            if (targetHealth != null && targetHealth.CheckCurrentHealth())
                continue;

            float distance = Vector3.Distance(
                transform.position,
                targetRoot.position
            );

            Debug.Log("Detected lock-on candidate: " + targetRoot.name);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = targetRoot;
            }
        }

        return nearestTarget;
    }

    private void SwitchToNextTarget()
    {
        lockedTarget = FindNearestValidTarget();

        if (lockedTarget == null)
        {
            UnlockTarget();
            Debug.Log("No other enemies nearby. Lock-on disabled.");
            return;
        }

        freeLookCamera.LookAt = lockedTarget;
        Debug.Log("Automatically switched target to: " + lockedTarget.name);
    }

    private void LockOnTarget()
    {
        lockedTarget = FindNearestValidTarget();

        if (lockedTarget == null)
        {
            Debug.Log("No valid enemies nearby!");
            return;
        }

        isLockedOn = true;
        freeLookCamera.LookAt = lockedTarget;
        Debug.Log("Locked onto: " + lockedTarget.name);
    }

    private void UnlockTarget()
    {
        isLockedOn = false;
        lockedTarget = null;

        // Restore original camera target.
        freeLookCamera.LookAt = originalFreeLookTarget;
        StartCoroutine(SmoothlyResetLookTargetPosition());
        Debug.Log("Target unlocked!");
    }

    private void FaceLockedTarget()
    {
        if (!isLockedOn || lockedTarget == null) return;

        Vector3 direction = lockedTarget.position - transform.position;
        direction.y = 0f; // Ignore vertical differences.
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation, 10f * Time.deltaTime);
    }

    void AimAtLockedTarget()
    {
        if (lockedTarget == null) return;
        lookTarget.position = lockedTarget.position;
    }

    public bool IsMoving()
    {
        if (moveDirection.magnitude >= 0.1f)
            return true;
        return false;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public void EnableMovement(bool set)
    {
        canMove = set;
    }

    private void ShootEvent()
    {
        shotMuzzle.Shoot();
    }

    private void Switch()
    {
        shotMuzzle.SwitchProjectile();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("NPC") && m_talkAction.IsPressed() && isGrounded)
        {
            other.GetComponent<NPCInteractable>().Speak();
        }
    }

    public void SetWeight(float value)
    {
        var data = aimConstraint.data;
        WeightedTransformArray sources = data.sourceObjects;

        var firstSource = sources.GetTransform(0);
        sources.SetWeight(0, value); // Set weight

        data.sourceObjects = sources;
        aimConstraint.data = data;
    }

    public void EnableAttackCollider(int move)
    {
        AudioManager.audioManager.PlaySFX(3);
        SetWeight(0.0f);
        foreach (TrailRenderer rend in meleeRenderers)
        {
            rend.enabled = true;
        }
        attackTriggers[move-1].GetComponent<Collider>().enabled = true;
    }

    public void DisableAttackCollider(int move)
    {
        SetWeight(1.0f);
        foreach (TrailRenderer rend in meleeRenderers)
        {
            rend.enabled = false;
        }
        attackTriggers[move-1].GetComponent<Collider>().enabled = false;
    }

    public void UseSpecial(int type)
    {
       switch (type)
        {
            case 1:
                if (UIHandler.handler.CheckSpecialPoints(10))
                {
                    UIHandler.handler.SetPanelActive();
                    SetWeight(0.0f);
                    animator.Play("ShootUp");
                    UIHandler.handler.UpdateSpecialPoints(-10);
                    UIHandler.handler.isUsingSpecial = true;
                    Time.timeScale = 1.0f;
                }
                break;
            case 2:
                if (UIHandler.handler.CheckSpecialPoints(20))
                {
                    UIHandler.handler.SetPanelActive();
                    animator.Play("BreathAttack");
                    shotMuzzle.BreathStream();
                    AudioManager.audioManager.PlaySFX(1);
                    UIHandler.handler.UpdateSpecialPoints(-20);
                    UIHandler.handler.isUsingSpecial = true;
                    Time.timeScale = 1.0f;
                }

                break;
            case 3:
                if (UIHandler.handler.CheckSpecialPoints(30))
                {
                    UIHandler.handler.SetPanelActive();
                    shotMuzzle.SetIgnited();
                    shotMuzzle.ReplenishEnergyPoints();
                    UIHandler.handler.UpdateSpecialPoints(-30);
                    UIHandler.handler.isUsingSpecial = true;
                    Time.timeScale = 1.0f;
                }
                break;
            default:
                break;
        }
    }

    void ShootUpward()
    {
        shotMuzzle.ShootUpward();
    }
    void RainDown()
    {
        StartCoroutine(shotMuzzle.RainDown(this.transform));
        UIHandler.handler.isUsingSpecial = false;
    }

    public void Freeze(float time)
    {
        // No change if already frozen
        if (isFrozen) return;

        foreach (Renderer renderer in filteredRenderers)
        {
            renderer.material = frozenMaterial;
        }
        
        canMove = false;
        animator.enabled = false;
        isFrozen = true;
        StopAllCoroutines();
        StartCoroutine(UnfreezeEnemyCoroutine(time));
    }

    private IEnumerator UnfreezeEnemyCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
        if (isFrozen)
            Unfreeze();
    }

    public void Unfreeze()
    {
        isFrozen = false;
        canMove = true;
        AudioManager.audioManager.PlaySFX(7);
        int i = 0;
        foreach (Renderer rend in filteredRenderers)
        {
            rend.material = originalMaterials[i];
            i++;
        }
        animator.enabled = true;
    }

    public bool IsFrozen()
    {
        return isFrozen;
    }

}

