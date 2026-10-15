using UnityEngine;

public class Player : MonoBehaviour
{

    private StateMechine stateMechine;
    private PlayerInputSet inputSet;


    public PlayerIdle_state idleState { get; private set; }  
    public Player_moveState moveState { get; private set; }

    public Vector2 movementInput { get; private set; }


    public void Awake()
    {
        stateMechine = new StateMechine();

        idleState = new PlayerIdle_state(stateMechine, "Idle" , this);
        moveState = new Player_moveState(stateMechine, "Move", this);

        inputSet = new PlayerInputSet();
    }

    public void Start()
    {
        stateMechine.Initialize(idleState);
    }

    public void Update()
    {
        stateMechine.UpdateActiveState();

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



}
