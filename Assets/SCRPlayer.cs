using UnityEngine;

public enum PlayerCode { CPU, P1, P2 }
public enum PositionCode { LEFTWALL, LEFT, RIGHT, RIGHTWALL }
public enum Direction { LEFT, NONE, RIGHT }

public class SCRPlayer : MonoBehaviour
{
    public Manager_Core MC;
    public SCRPlayer opponent;

    private Rigidbody2D RB2;
    private SpriteRenderer SR;

    //Player state
    public PlayerCode playerPort;
    public PositionCode positionOnStage;
    KeyCode K_Left, K_Right, K_Down;
    private bool facingLeft;
    private bool grounded;
    
    public float dashTime, maxDashTime, dashSpeed, dashCount, superDashMult, superDodgeMult;
    public Direction dashState;
    public float gravity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB2 = GetComponent<Rigidbody2D>();
        SR = GetComponent<SpriteRenderer>();
        dashState = Direction.NONE;

        if (playerPort == PlayerCode.P2)
        {
            K_Left = KeyCode.LeftArrow; 
            K_Right = KeyCode.RightArrow;
            K_Down = KeyCode.DownArrow;
        }
        else if(playerPort == PlayerCode.P1)
        {
            K_Left = KeyCode.A; 
            K_Right = KeyCode.D;
            K_Down = KeyCode.S;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(dashTime > 0)
        {
            dashTime -= Time.deltaTime;
            if(dashTime <= 0)
            {
                dashTime = 0;
                RB2.linearVelocity = Vector2.zero;
                dashCount = 0;
                dashState = Direction.NONE;
            }
            else
            {
                /*If moving away too far, move closer
                if (Mathf.Abs(transform.position.x - opponent.transform.position.x) > MC.screenWidth )
                {
                    //Check which is further right
                    if(positionOnStage < PositionCode.RIGHT)
                    {
                        RB2.position = new Vector3(opponent.transform.position.x - MC.screenWidth, RB2.position.y, 0);
                    }
                    else
                    {
                        RB2.position = new Vector3(opponent.transform.position.x + MC.screenWidth, RB2.position.y, 0);
                    }
                }
                */
            }
        }

        if (Input.GetKeyDown(K_Down))
        {
            dashTime = 0;
            RB2.linearVelocity = Vector2.zero;
            dashCount = 0;
            dashState = Direction.NONE;
        }

        //If not moving, update which way you are facing
        if(dashCount == 0)
        {
            if (transform.position.x < opponent.transform.position.x)
                ChangeFacing(false);
            else if (transform.position.x > opponent.transform.position.x)
                ChangeFacing(true);
        }

        //Check left or right input
        if (dashCount < 2)
        {
            //Are we dashing forwards?
            bool forwards = false;

            if (dashState == Direction.LEFT && facingLeft)
                forwards = true;
            else if (dashState == Direction.RIGHT && !facingLeft)
                forwards = true;

            if (Input.GetKeyDown(K_Left) && !Input.GetKeyDown(K_Right))
            {
                Dash(true, facingLeft, dashCount > 0, forwards);
                dashState = Direction.LEFT;
            }
            else if (Input.GetKeyDown(K_Right) && !Input.GetKeyDown(K_Left))
            {
                Dash(false, facingLeft, dashCount > 0, forwards);
                dashState = Direction.RIGHT;
            }
        }

        //Apply gravity
        RB2.linearVelocityY -= gravity * Time.deltaTime;
    }

    private void Dash(bool requestingLeftDash, bool facingLeft, bool isDashing, bool isDashingForwards)
    {
        bool advancingDash = true;

        if (requestingLeftDash ^ facingLeft)
            advancingDash = false;

        float dashX = dashSpeed * (requestingLeftDash ? -1 : 1);

        if (advancingDash && !isDashingForwards && isDashing)
        {
            //Superdash input 
            RB2.linearVelocity = new Vector2(dashX * superDashMult, 0);
            dashTime = maxDashTime;
            dashCount++;
        }
        else if (!advancingDash && isDashingForwards && isDashing)
        {
            //Superdodge input
            RB2.linearVelocity = new Vector2(dashX, 0);
            dashTime = maxDashTime * superDodgeMult;
            dashCount++;
        }
        else if (advancingDash)
        {
            //Dash Input
            RB2.linearVelocity = new Vector2(dashX, 0);
            dashTime = maxDashTime;
            dashCount++;
        }
        else
        {
            //Dodge Input
            RB2.linearVelocity = new Vector2(dashX, 0);
            dashTime = maxDashTime;
            dashCount++;
        }

    }

    private void ChangeFacing(bool faceLeft)
    {
        facingLeft = faceLeft;
        SR.flipX = faceLeft;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = true;
            Debug.Log("Now Grounded!");
        }
    }

}
