using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Player : MonoBehaviour
{

    private StateMechine stateMechine;
    public PlayerInputSet inputSet { get; private set; }

    public Animator anim { get; private set; }

    public PlayerIdle_state idleState { get; private set; }  
    public Player_moveState moveState { get; private set; }
    public Player_jumpState jumpState { get; private set; }
    public Player_fallState fallState { get; private set; }
    public Player_wallJumpState wallJumpState { get; private set; }
    public Player_basicAttackState basicAttackState { get; private set; }
    public Player_jumpAttackState jumpAttackState { get; private set; }


    public Player_dashState dashState { get; private set; }

    public Player_wallSlideState wallSlideState { get; private set; }


    public Rigidbody2D rb { get; private set; }

    public Vector2 movementInput { get; private set; }



    [Header("Movement")]
    public float moveSpeed = 5f;
    public float JumpForce = 10f;
    public Vector2 wallJumpForce;

    [Header("Attack details")]
    public List<Vector2> AttackVelocity;
    public Vector2 jumpAttackVelocity;
    public float AttackVelocityDuaration = .1f;
    public float ComboResetTime = 1;
    private Coroutine queuedAttackCo;
    

    [Range(0,1)]
    public float inMoveAirMultiplier = .7f;

    [Range (0,1)]
    public float wallSlideSlowMultiplier = .7f;

    [Space]
    public float dashDuaration = .25f;
    public float dashCooldown = .25f;
    public float dashCooldownTimer=0;
    public float dashSpeed = 20;

    private bool isFaceRight = true;
    public int faceingDirection { get; private set; } = 1;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform secondaryWallCheck;

    public bool primaryWallDetection {  get; private set; }
    public bool secondaryWallDetection { get; private set; }
    public bool isGrounded { get; private set; }
    public bool isFacingWall { get; private set; }

    public void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMechine = new StateMechine();
        inputSet = new PlayerInputSet();


        idleState = new PlayerIdle_state(stateMechine, "Idle" , this);
        moveState = new Player_moveState(stateMechine, "Move", this);
        jumpState = new Player_jumpState(stateMechine, "jumpFall", this);
        fallState = new Player_fallState(stateMechine, "jumpFall", this);
        wallSlideState = new Player_wallSlideState(stateMechine, "wallSlide", this);
        wallJumpState = new Player_wallJumpState(stateMechine, "jumpFall", this);
        dashState = new Player_dashState(stateMechine, "dash", this);
        basicAttackState = new Player_basicAttackState(stateMechine, "basicAttack", this);
        jumpAttackState = new Player_jumpAttackState(stateMechine, "jumpAttack" , this);

        groundLayer = LayerMask.GetMask("Ground");
    }

    public void Start()
    {
        stateMechine.Initialize(idleState);
    }

    public void Update()
    {
        stateMechine.UpdateActiveState();
        handleCollisionDetection();
        handleDashCooldown();


    }

    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);
        
            queuedAttackCo = StartCoroutine(enterAttackStateWithDelayedCo());
    }

    private void handleDashCooldown()
    {
        dashCooldownTimer-=Time.deltaTime;
    }

    private IEnumerator enterAttackStateWithDelayedCo()
    {
        yield return new WaitForEndOfFrame();
        stateMechine.changeState(basicAttackState);
    }
    private void OnEnable()
    {
        inputSet.Enable();

        inputSet.Player.movment.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        inputSet.Player.movment.canceled += ctx => movementInput = Vector2.zero;
    }

    private void OnDisable()
    {
        inputSet.Disable();
    }

    public void handleFlip()
    {
        if (movementInput.x > 0 && !isFaceRight)
        {
            flip();
        }
        else if (movementInput.x < 0 && isFaceRight)
        {
            flip();
        }
    }

    public void flip()
    {
        transform.Rotate(0f, 180f, 0f);
        isFaceRight = !isFaceRight;
        faceingDirection *= -1;
    }

    public void callAnimationTrigger()
    {
        stateMechine.currentState.callAnimationTrigger();
    }


    public void setVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        handleFlip();
    }

    private void handleCollisionDetection()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckRadius, groundLayer);
        primaryWallDetection = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * faceingDirection, wallCheckDistance, groundLayer);
        secondaryWallDetection  = Physics2D.Raycast(secondaryWallCheck.position,Vector2.right *  faceingDirection , wallCheckDistance,groundLayer);   
        isFacingWall = primaryWallDetection && secondaryWallDetection;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position , new Vector3(transform.position.x, transform.position.y - groundCheckRadius));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(faceingDirection * wallCheckDistance , 0));
        Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(faceingDirection * wallCheckDistance, 0));

    }
}
