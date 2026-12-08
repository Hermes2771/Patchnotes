using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class LevelHandler : MonoBehaviour
{
    [SerializeField] private int lives;
    [SerializeField] private TMP_Text lives_label;
    [SerializeField] private int checkpoint;
    CheckpointCode curr_checkpoint;
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private AudioPlayer audio_player;

    void Awake()
    {
        UpdateLives();
    }

    void UpdateLives()
    {
        lives_label.text = "Lives: " + lives.ToString();
    }

    public void UpdateCheckpoint(int new_count, CheckpointCode point)
    {
        if (new_count > checkpoint)
        {
            checkpoint = new_count;
            curr_checkpoint = point;
        }
    }

    public void SubtractLife()
    {
        lives--;
        audio_player.PlaySFX(Camera.main.transform.position, "LoseLife");
        player_core.player_rb.linearVelocity = Vector3.zero;
        

        if (lives > 0)
        {
            UpdateLives();

            if (checkpoint > 0)
            {
                curr_checkpoint.TeleportToCheckpoint(player_core.player_rb);
            }
            else
            {
                player_core.ReposToSafe();
            }
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }
    }
}
