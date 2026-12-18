using UnityEngine;
using System.Collections;
using System;
using DG.Tweening;
using Unity.VisualScripting;

public class PlayerCore : MonoBehaviour
{
    public Rigidbody player_rb;
    [SerializeField] private PlayerStates player_state;

    public float move_speed;
    [SerializeField] private float max_speed;

    [Header("Dash")]
    [SerializeField] private Animator player_animator;
    [SerializeField] private float dash_power;
    [SerializeField] private float dash_cd;

    [Header("Jump")]
    public float jump_power;
    int last_recall; // Time since last recall
    bool can_ground = true; // If the player CAN be grounded
    bool is_grounded; // If the player is currently grounded
    int ground_layer = 8;

    [Header("Data")]
    public Vector3 safe_pos;
    int dash_right = Animator.StringToHash("DashRight");
    int dash_left  = Animator.StringToHash("DashLeft");
    RigidbodyConstraints frozen = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
    public float dist;

    void Start()
    {
        try
        {
            UpdateHandler update_handler = GameObject.FindAnyObjectByType<UpdateHandler>();
            update_handler.RegisterUpdate(Updates);
            update_handler.RegisterFUpdate(FixedUpdates);
        }
        catch (Exception)
        {
            UpdateHandler update_handler = gameObject.AddComponent<UpdateHandler>();
            update_handler.RegisterUpdate(Updates);
            update_handler.RegisterFUpdate(FixedUpdates);
            
        }
    }

    void Updates()
    {
        PlayerInputs();
    }

    void FixedUpdates()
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

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            player_rb.linearVelocity = new Vector3(0f, -dash_power, 0f);
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && player_state != PlayerStates.Dashing)
        {
            if (move_dir == Vector3.zero)
            {
                move_dir = Vector3.right;
            }

            if (move_dir.x > 0)
            {
                player_animator.Play(dash_right);
            }
            else
            {
                player_animator.Play(dash_left);
            }

            player_state = PlayerStates.Dashing;
            player_rb.AddForce(move_dir * dash_power, ForceMode.VelocityChange);
            StartCoroutine(DashRelease());

            return;
        }

        if (Input.GetKey(KeyCode.Space) && is_grounded && can_ground)
        {
            player_rb.linearVelocity = new Vector3(player_rb.linearVelocity.x, jump_power, 0f);
            is_grounded = false;
            StartCoroutine(JumpCooldown());
        }

        if (move_dir != Vector3.zero)
        {
            if (is_grounded)
            {
                player_rb.AddForce(move_dir * move_speed, ForceMode.VelocityChange);
            }
            else if (!is_grounded && player_state != PlayerStates.Dashing)
            {
                player_rb.AddForce((move_dir * move_speed) / 5f, ForceMode.VelocityChange);
            }
        }
    }

    void FreezeYPos()
    {
        player_rb.constraints = frozen;
    }

    void UnfreezeYPos()
    {
        player_rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    public void ResetToStart(Vector3 origin)
    {
        transform.DOKill(false);

        player_rb.position = origin;
        player_rb.isKinematic = false;
    }

    void CheckGrounded()
    {
        if (!can_ground) return;
        Vector3 char_left = RaycastAt(transform.position - new Vector3(transform.localScale.x / 2, 0f, 0f), -Vector3.up, dist, ground_layer);
        Vector3 char_right = RaycastAt(transform.position + new Vector3(transform.localScale.x / 2, 0f, 0f), -Vector3.up, dist, ground_layer);

        if (char_left != Vector3.zero || char_right != Vector3.zero)
        {
            if (player_state == PlayerStates.Dashing)
            {
                player_state = PlayerStates.FreeMove;
                UnfreezeYPos();
            }

            last_recall++;

            if (last_recall > 360)
            {
                last_recall = 0;
                safe_pos = (char_left) == Vector3.zero ? char_right : char_left;
            }

            is_grounded = true;
        }
        else
        {
            is_grounded = false;
        }
    }

    Vector3 RaycastAt(Vector3 pos, Vector3 dir, float dist, int layer)
    {
        RaycastHit ray;
       // Debug.DrawRay(pos, dir * dist, Color.red, 5f);
        

        if (Physics.Raycast(pos, dir, out ray, dist, layer))
        {
            return ray.point;
        }

        return Vector3.zero;
    }

    IEnumerator DashRelease()
    {
        FreezeYPos();
        yield return new WaitForSeconds(0.3f);
        player_state = PlayerStates.FreeMove;
        UnfreezeYPos();
    }

    public void ReposToSafe()
    {
        player_rb.position = safe_pos;
    }

    IEnumerator JumpCooldown()
    {
        can_ground = false;
        yield return new WaitForSeconds(0.3f);
        can_ground = true;
    }
}
