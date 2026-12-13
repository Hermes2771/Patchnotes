using UnityEngine;

public enum CameraState {None, Frozen, Tracking};
public enum PlayerStates {None, Frozen, FreeMove, Dashing}

public class ConstructorSuperClass : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}


public class PlayerClass
{
    public Vector3 base_size;
    public Vector3 bonus_size;

    // SPEED
    public float base_speed;
    public float bonus_speed;
    // JUMP POWER
    public float base_jump;
    public float bonus_jump;

    // LIVES
    public int lives;
    public int max_lives;

    public PlayerClass(Vector3 base_size, float base_speed, float base_jump, int lives, int max_lives)
    {
        this.base_size = base_size;
        this.base_speed = base_speed;
        this.base_jump = base_jump;
        this.lives = lives;
        this.max_lives = max_lives;
    }

    public void UpdatePlayerStats(PlayerCore player_core)
    {
        float move_speed = base_speed + bonus_speed;
        float jump_power = base_jump + bonus_jump;
        Vector3 size = base_size + bonus_size;
        this.lives = max_lives;

        player_core.move_speed = move_speed;
        player_core.jump_power = jump_power;
        player_core.transform.localScale = size;
    }
}