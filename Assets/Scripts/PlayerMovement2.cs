/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SHG.AnimatorCoder;

public class PlayerMovement2 : AnimatorCoder
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private BoxCollider2D groundCheck;
    [SerializeField] private LayerMask ground;
    
    public static PlayerMovement2 instance;
    private float movement = 0;
    private Rigidbody2D rb;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        Initialize();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement = Input.GetAxisRaw("Horizontal");
        CheckHit();
        CheckAttack();
        CheckJump();
        DefaultAnimation(0);

        void CheckHit()
        {
            if (!Input.GetKeyDown(KeyCode.LeftControl)) return;

            SetLocked(false, 0);
            Play(new(Animations.Hang_Death_Right, true, new()));
        }

        void CheckJump()
        {
            if(GetBool(Parameters.GROUNDED) && Input.GetKeyDown(KeyCode.Space))
            {
                rb.velocity = new(rb.velocity.x, jumpHeight);
                Play(new(Animations.
            }
        ]

        void CheckAttack()
        {
            if(Input.GetKeyDown(KeyCode.LeftShift)) return;

            Play(new(Animations.Hang_Attack1_Right, true, new()));
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new(movementSpeed * movement, rb.velocity.y);
        SetBool(Parameters.GROUNDED, groundCheck.IsTouchingLayers(ground));
        SetBool(Parameters.FALLING, !GetBool(Parameters.GROUNDED) && rb.velocity.y < 0);
    }
    
    public override void DefaultAnimation(int layer)
    {
        if (movement == 0) Play(new(Animations.Hang_Idle_Right));
        else Play(new(Animations.Hang_Run_Right));

        //if (GetCurrentAnimation(0) == Animations.Hang_Attack1_Right && movement != 0) Play(new(Animations.Hang_Idle_Left));
        //else Play(new(Animations.Hang_Run_Left));
    }
}
*/