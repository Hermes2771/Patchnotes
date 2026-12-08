using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class LevelHandler : MonoBehaviour
{
    [SerializeField] private int lives;
    [SerializeField] private TMP_Text lives_label;
    [SerializeField] private int checkpoint;
    CheckpointCode curr_checkpoint;
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private AudioPlayer audio_player;
    [SerializeField] private CameraController camera_controller;
    LoadingScreenCore lsc;

    [Header("Patchnote UI")]
    [SerializeField] private Animator patchnote_anim;

    void Awake()
    {
        UpdateLives();
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
    }

    void UpdateLives()
    {
        lives_label.text = "Lives: " + lives.ToString();
    }

    public bool UpdateCheckpoint(int new_count, CheckpointCode point)
    {
        if (new_count > checkpoint)
        {
            checkpoint = new_count;
            curr_checkpoint = point;
            return true;
        }

        return false;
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

    public void LoopGame(Rigidbody rb, Transform middle)
    {
        Transform player_transform = rb.transform;

        rb.isKinematic = true;
        player_transform.DOScale(Vector3.zero, 0.5f);
        player_transform.DOMove(middle.position, 0.3f);

        camera_controller.ChangeState(CameraState.Frozen);
        camera_controller.transform.DOMove(middle.position, 1.5f);

        lsc.FakeLSC(lsc.original, delegate {patchnote_anim.gameObject.SetActive(true); patchnote_anim.Play("NewDebuff"); });
    }
}
