using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Unity.VisualScripting;

public class CharacterController : MonoBehaviour
{
    [HideInInspector] public Rigidbody rb;

    [Header("Movement")]
    public float baseSpeed = 8f;
    private bool isGrounded;

    [Header("Ground & Wall Checkers")]
    public CollisionDetectorRaycast bottomCollider;
    public CollisionDetectorRaycast rightCollider;
    public CollisionDetectorRaycast leftCollider;

    [Header("Jumping")]
    public float jumpForce = 10f;
    bool jumpInitiated = false;
    float lastSpeedBeforeTakeoff;

    [Header("Look Around")]
    public Transform cameraHolder;
    public float mouseSensitivity = 300f;
    public float verticalClampAngle = 90f;
    public float horizontalClampAngle = 90f;
    float verticalRotation = 0f;

    [Header("Sliding")]
    public float slideSpeedThreshold = 6f;
    public float addedSlideSpeed = 3f;
    public float slideSpeedDampening = 0.99f;
    public float keepSlidingSpeedThreshold = 3f;
    public float slideSteeringPower = 0.5f;

    bool isSliding = false;
    bool slideInitiated = false;

    [Header("Wall Running")]
    public bool fallWhileWallRunning;
    public float keepWallRunningSpeedThreshold = 3f;
    public Transform playerCameraZRotator;
    float wallRunStartingSpeed;

    //public int levelLayer;

    bool isWallRunning = false;
    bool onRightWall = false;
    public bool activeGrapple;
    public bool swinging;
    public FirstPersonLook cam;
    public float grappleFov = 95f;
    public Camera DoFov;

    Vector3 lastPosition;
    [HideInInspector] public Vector3 displacement;

    [Header("Cinema Mode")]
    public GameObject playerCamera;
    public GameObject uiCanvas;
    bool cinemaMode;

    [Header("Visual")]
    [SerializeField] private GameObject playerVisual;

    private bool enableMovementOnNextTouch;
    private Vector3 velocityToSet;
    public bool freeze;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastPosition = transform.position;

        if (playerVisual == null)
        {
            Debug.LogWarning("playerVisual not assigned! Sliding animations will not work properly.");
        }
    }

    void Update()
    {
        if (freeze)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space)) jumpInitiated = true;
        if (Input.GetKeyDown(KeyCode.LeftShift)) slideInitiated = true;

        LookUpAndDownWithCamera();
        RotateBodyHorizontally();

        if (Input.GetKeyDown(KeyCode.C))
        {
            cinemaMode = !cinemaMode;
            playerCamera.SetActive(!cinemaMode);
            uiCanvas.SetActive(!cinemaMode);
        }
    }

    void FixedUpdate()
    {
        bottomCollider.CheckCollision();
        rightCollider.CheckCollision();
        leftCollider.CheckCollision();

        WallRun();
        Move();
        Jump();
        Slide();

        SetIsGrounded(bottomCollider.IsColliding);

        displacement = (transform.position - lastPosition) * 50;
        lastPosition = transform.position;

        // Extra safety: forcibly lock Y movement during wallrunning
        if (isWallRunning && !fallWhileWallRunning)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = 0f;
            rb.linearVelocity = vel;
        }
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 movementDirection = transform.right * x + transform.forward * z;

        if (isSliding || isWallRunning) return;

        if (movementDirection == Vector3.zero)
        {
            if (isGrounded) rb.linearVelocity *= 0.6f;
            return;
        }

        float horizontalSpeed = new Vector3(displacement.x, 0, displacement.z).magnitude;
        float speedToApply = Mathf.Max(baseSpeed, horizontalSpeed);

        if (!isGrounded) speedToApply = lastSpeedBeforeTakeoff;
        if (speedToApply > baseSpeed) speedToApply *= isGrounded ? 0.985f : 0.99f;

        Vector3 newVelocity = movementDirection.normalized * speedToApply;
        newVelocity.y = rb.linearVelocity.y;

        if (isGrounded) rb.linearVelocity = newVelocity;
        else rb.AddForce(movementDirection.normalized * speedToApply, ForceMode.Force);
    }
    void Jump()
    {
        if (jumpInitiated)
        {
            jumpInitiated = false;
            if (!isGrounded) return;

            lastSpeedBeforeTakeoff = displacement.magnitude;
            rb.linearVelocity += Vector3.up * jumpForce;
        }
    }

    void Slide()
    {
        if (slideInitiated)
        {
            if (!isGrounded) return;
            slideInitiated = false;
            if (isSliding) return;

            float horizontalSpeed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
            if (horizontalSpeed < slideSpeedThreshold) return;

            StartSliding();
        }

        if (isSliding)
        {
            Vector3 newVelocity = rb.linearVelocity * slideSpeedDampening;

            if (newVelocity.magnitude > keepSlidingSpeedThreshold)
            {
                newVelocity.y = Mathf.Max(newVelocity.y, 0);
                rb.linearVelocity = newVelocity;
            }
            else StopSliding();
        }
    }

    void StartSliding()
    {
        slideInitiated = false;
        SetIsSliding(true);

        if (cameraHolder != null)
            cameraHolder.DOLocalMoveY(cameraHolder.localPosition.y - 0.4f, 0.2f);

        if (playerVisual != null)
        {
            playerVisual.transform.DOLocalRotate(new Vector3(-20, 0, 0), 0.2f);
            playerVisual.transform.DOLocalMoveY(-0.2f, 0.2f);
        }

        float currSpeedModifier = Mathf.Clamp(rb.linearVelocity.magnitude / 40, 0, 1);
        float boost = addedSlideSpeed + Mathf.Lerp(0, addedSlideSpeed * 2f, currSpeedModifier);
        Vector3 direction = rb.linearVelocity.normalized;
        rb.linearVelocity = direction * (displacement.magnitude + boost);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, 0), rb.linearVelocity.z);
    }

    void StopSliding()
    {
        SetIsSliding(false);

        if (cameraHolder != null)
            cameraHolder.DOLocalMoveY(cameraHolder.localPosition.y + 0.4f, 0.2f);

        if (playerVisual != null)
        {
            playerVisual.transform.DOLocalRotate(Vector3.zero, 0.2f);
            playerVisual.transform.DOLocalMoveY(0f, 0.2f);
        }
    }

    void SetIsSliding(bool state)
    {
        isSliding = state;
        if (PlayerStatesManager.instance) PlayerStatesManager.instance.SetSlidingState(isSliding);
    }

    void WallRun()
    {
        bool nearWall = leftCollider.IsColliding || rightCollider.IsColliding;

        if (jumpInitiated && (!isGrounded || nearWall))
        {
            if (isWallRunning)
            {
                Vector3 jumpDirection = Vector3.up;
                int directionCount = 1;

                if (Input.GetAxisRaw("Vertical") > 0)
                {
                    jumpDirection += transform.forward;
                    directionCount++;
                }

                if (Input.GetAxisRaw("Horizontal") < 0 && onRightWall)
                {
                    jumpDirection += rightCollider.outHit.normal;
                    directionCount++;
                }
                else if (Input.GetAxisRaw("Horizontal") > 0 && !onRightWall)
                {
                    jumpDirection += leftCollider.outHit.normal;
                    directionCount++;
                }

                float magnitude = 1 + (directionCount - 1) * 0.25f;
                jumpDirection = jumpDirection.normalized * magnitude;
                rb.AddForce(jumpDirection * jumpForce, ForceMode.Impulse);

                StopWallRunning();
            }
            else
            {
                if (leftCollider.IsColliding) StartWallRunning(false);
                else if (rightCollider.IsColliding) StartWallRunning(true);
            }

            jumpInitiated = false;
        }

        if (isWallRunning)
        {
            if (isGrounded || (!leftCollider.IsColliding && !rightCollider.IsColliding))
            {
                StopWallRunning();
                return;
            }

            onRightWall = rightCollider.IsColliding;
            var col = onRightWall ? rightCollider : leftCollider;
            Vector3 wallNormal = col.outHit.normal;

            Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);
            if ((transform.forward - wallForward).magnitude > (transform.forward + wallForward).magnitude)
                wallForward = -wallForward;

            // Force horizontal-only movement
            rb.linearVelocity = wallForward * wallRunStartingSpeed;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            if (rb.linearVelocity.magnitude < keepWallRunningSpeedThreshold)
            {
                StopWallRunning();
                return;
            }

            rb.AddForce(-wallNormal * 100, ForceMode.Force);
        }
    }

    void StartWallRunning(bool rightWall)
    {
        SetIsWallRunning(true);
        if (!fallWhileWallRunning) rb.useGravity = false;

        if (playerCameraZRotator != null)
            playerCameraZRotator.DOLocalRotate(new Vector3(0, 0, rightWall ? 20 : -20), 0.2f);

        if (playerVisual != null)
            playerVisual.transform.DOLocalRotate(new Vector3(0, 0, rightWall ? 20 : -20), 0.2f);

        wallRunStartingSpeed = rb.linearVelocity.magnitude;
    }

    void StopWallRunning()
    {
        SetIsWallRunning(false);
        if (!fallWhileWallRunning) rb.useGravity = true;

        if (playerCameraZRotator != null)
            playerCameraZRotator.DOLocalRotate(Vector3.zero, 0.2f);

        if (playerVisual != null)
            playerVisual.transform.DOLocalRotate(Vector3.zero, 0.2f);
    }

    void SetIsWallRunning(bool state)
    {
        isWallRunning = state;
        if (PlayerStatesManager.instance) PlayerStatesManager.instance.SetWallRunningState(isWallRunning);
    }

    void RotateBodyHorizontally()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0f, mouseX, 0f);

        if (isSliding)
        {
            Vector3 newVelocity = rb.linearVelocity;
            newVelocity = Quaternion.Euler(0, mouseX * slideSteeringPower, 0) * newVelocity;
            rb.linearVelocity = newVelocity;
        }
    }

    void LookUpAndDownWithCamera()
    {
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalClampAngle, verticalClampAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    void SetIsGrounded(bool state)
    {
        isGrounded = state;
        if (PlayerStatesManager.instance) PlayerStatesManager.instance.SetGroundedState(isGrounded);
        if (!isGrounded && isSliding) StopSliding();
    }

    public void JumpToPosition(Vector3 targetPosition, float trajectoryHeight)
    {
        activeGrapple = true;

        velocityToSet = CalculateJumpVelocity(transform.position, targetPosition, trajectoryHeight);

        if (isWallRunning)
        {
            // Prevent Y-axis movement during wallrunning
            velocityToSet.y = 0f;
        }

        Invoke(nameof(SetVelocity), 0.1f);
        Invoke(nameof(ResetRestrictions), 3f);
    }

    private void SetVelocity()
    {
        enableMovementOnNextTouch = true;

        if (isWallRunning)
        {
            // Clamp vertical movement
            Vector3 vel = velocityToSet;
            vel.y = 0f;
            rb.linearVelocity = vel;
        }
        else
        {
            rb.linearVelocity = velocityToSet;
        }
    }

    public void ResetRestrictions()
    {
        activeGrapple = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (enableMovementOnNextTouch)
        {
            enableMovementOnNextTouch = false;
            ResetRestrictions();
            GetComponent<Grappling>()?.StopGrapple();
        }
    }

    public Vector3 CalculateJumpVelocity(Vector3 startPoint, Vector3 endPoint, float trajectoryHeight)
    {
        float gravity = Physics.gravity.y;
        float displacementY = endPoint.y - startPoint.y;
        Vector3 displacementXZ = new Vector3(endPoint.x - startPoint.x, 0f, endPoint.z - startPoint.z);

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 velocityXZ = displacementXZ / (Mathf.Sqrt(-2 * trajectoryHeight / gravity) + Mathf.Sqrt(2 * (displacementY - trajectoryHeight) / gravity));

        return velocityXZ + velocityY;
    }
}
