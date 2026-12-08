using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public enum PlayerStates {None, Frozen, FreeMove, Dashing}
public class PlayerCore : MonoBehaviour
{
    public Rigidbody player_rb;
    [SerializeField] private PlayerStates player_state;

    [SerializeField] private float move_speed;
    [SerializeField] private float max_speed;

    [Header("Dash")]
    [SerializeField] private Animator player_animator;
    [SerializeField] private float dash_power;
    [SerializeField] private float dash_cd;

    [Header("Jump")]
    [SerializeField] private float jump_power;
    bool can_ground = true;
    bool is_grounded;
    int ground_layer;

    [Header("Data")]
    [SerializeField] private Vector3 safe_pos;
    RigidbodyConstraints frozen;


    void Awake()
    {
        ground_layer = 1 << LayerMask.NameToLayer("Ground");
        frozen =  RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationX;
    }

    void Update()
    {
        PlayerInputs();
    }

    void FixedUpdate()
    {
        CheckGrounded();
    }

    void PlayerInputs()
    {
        if (player_state != PlayerStates.FreeMove) return;

        Vector3 move_dir = Vector3.zero;
    
        if (Input.GetKey(KeyCode.A))
        {
            move_dir -= Vector3.right;
        }

        if (Input.GetKey(KeyCode.D))
        {
            move_dir += Vector3.right;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (move_dir == Vector3.zero)
            {
                move_dir = Vector3.right;
            }

            if (move_dir.x > 0)
            {
                player_animator.Play("DashRight");
            }
            else
            {
                player_animator.Play("DashLeft");
            }

            FreezeYPos();
            player_state = PlayerStates.Dashing;
            player_rb.AddForce(move_dir * dash_power, ForceMode.VelocityChange);
            StartCoroutine(PlayerDash());

            return;
        }

        if (Input.GetKey(KeyCode.Space) && is_grounded && can_ground)
        {
            player_rb.AddForce(Vector3.up * jump_power, ForceMode.VelocityChange);
            is_grounded = false;
            StartCoroutine(JumpCooldown());
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }

        player_rb.AddForce(move_dir * move_speed, ForceMode.Impulse);
        CapSpeed();
    }

    void FreezeYPos()
    {
        player_rb.constraints = frozen;
    }

    void UnfreezeYPos()
    {
        player_rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    void CheckGrounded()
    {
        if (!can_ground) return;
        RaycastHit ray;

        if (Physics.Raycast(transform.position, -Vector3.up, out ray, 1f, ground_layer))
        {
            safe_pos = ray.point;
            is_grounded = true;
        }
        else
        {
            is_grounded = false;
        }
    }

    public void ReposToSafe()
    {
        player_rb.position = safe_pos;
    }

    IEnumerator PlayerDash()
    {
        yield return new WaitForSeconds(dash_cd);
        player_state = PlayerStates.FreeMove;
        UnfreezeYPos();
    }

    IEnumerator JumpCooldown()
    {
        can_ground = false;
        yield return new WaitForSeconds(0.3f);
        can_ground = true;
    }

    void CapSpeed()
    {
        float y_velocity = player_rb.linearVelocity.y;
        float x_velocity = player_rb.linearVelocity.x;

        if (x_velocity < 0.4f)
        {
            player_rb.linearVelocity = new Vector3(0f, y_velocity, 0f);
        }

        Vector3 altered = new Vector3(
            Mathf.Clamp(player_rb.linearVelocity.x, -max_speed, max_speed),
            player_rb.linearVelocity.y,
            Mathf.Clamp(player_rb.linearVelocity.z, -max_speed, max_speed)
        ).normalized;

        altered.y = y_velocity; // Must be reset otherwise player falls slowly
        player_rb.linearVelocity = altered;
    }
}
