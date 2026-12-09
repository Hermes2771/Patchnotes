using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections.Generic;
using System;
using System.Linq;

public class LevelHandler : MonoBehaviour
{
    [SerializeField] private int lives;
    [SerializeField] private TMP_Text lives_label;

    [Header("Checkpoint")]
    [SerializeField] private int checkpoint;
    [SerializeField] private List<CheckpointCode> checkpoints = new List<CheckpointCode>();
    CheckpointCode curr_checkpoint;

    [Header("Component References")]
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private AudioPlayer audio_player;
    [SerializeField] private CameraController camera_controller;
    LoadingScreenCore lsc;

    [Header("Patchnote UI")]
    [SerializeField] private Animator patchnote_anim;
    [SerializeField] private TMP_Text debuff_text;
    [SerializeField] bool attempt_reset = false;
    bool looping = false;
    [SerializeField] bool scary = false;
    Vector3 start_pos;
    [SerializeField] Animator jumpscare_anim;
    [SerializeField] private Transform canvas;


    [Header("Debuffs")]
    Dictionary<string, bool> debuffs = new Dictionary<string, bool>()
    {
        {"ReducedGravity", false},
        {"NoCheckpoints", false},
        {"5xSimulationSpeed", false},
        {"SuperZoom", false},
        {"SuperMassive", false},
        {"SuperScary", false}
    };

    Dictionary<string, Action> debuff_relations = new Dictionary<string, Action>();

    public void InterpretDebuffs()
    {
        for (int i = 0; i < debuffs.Count; i++)
        {
            KeyValuePair<string, bool> curr = debuffs.ElementAt(i);

            if (curr.Value)
            {
                debuff_relations[curr.Key].Invoke();
            }
        }
    }

    void SuperZoom()
    {
        camera_controller.offset.z = -150f;
    }

    void RemoveCheckpoints()
    {
        for (int i = 0; i < checkpoints.Count; i++)
        {
            checkpoints[i].gameObject.SetActive(false);
        }
    }

    void IncreaseScale()
    {
        player_core.transform.localScale = Vector3.one * 3f;
    }

    void IncreaseSimSpeed()
    {
        Time.timeScale = 5f;
    }

    void ReduceGravity()
    {
        Physics.gravity = new Vector3(0, -19.6f, 0);
    }

    void Update()
    {
        if (Input.anyKeyDown && attempt_reset)
        {
            attempt_reset = false;
            ResetGame();
            patchnote_anim.Play("DisableNotes");
            lsc.FakeLSC(lsc.transparent, null);
            looping = false;
        }

        if (scary)
        {
            float chance = 1f;
            float rand = UnityEngine.Random.Range(0f, 100f);
            Debug.Log("Rand: " + rand);

            if (rand < chance)
            {
                CreateJumpscare();
            }
        }
    }


    void CreateJumpscare()
    {
        Animator jumpscare = Instantiate(jumpscare_anim);
        jumpscare.transform.SetParent(canvas);
        audio_player.PlaySFX(Camera.main.transform.position, "Cough");
    }


    public void AllowReset()
    {
        Debug.Log("Allowing reset!");
        attempt_reset = true;
    }


    void Awake()
    {
        UpdateLives();
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();

        debuff_relations.Add("ReducedGravity", ReduceGravity);
        debuff_relations.Add("NoCheckpoints", RemoveCheckpoints);
        debuff_relations.Add("5xSimulationSpeed", IncreaseSimSpeed);
        debuff_relations.Add("SuperZoom", SuperZoom);
        debuff_relations.Add("SuperMassive", IncreaseScale);
        debuff_relations.Add("SuperScary", delegate {scary = true;});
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

    void ResetGame()
    {
        checkpoint = 0;
        lives = 3;
        curr_checkpoint = null;

        player_core.player_rb.linearVelocity = Vector3.zero;
        player_core.player_rb.position = start_pos;
        player_core.player_rb.isKinematic = false;
        player_core.transform.localScale = Vector3.one;
        player_core.jump_power = 17;
        camera_controller.ChangeState(CameraState.Tracking);
        
    }

    string SelectRandomDebuff()
    {
        bool completed = true;
        string debuff = null;

        for (int i = 0; i < debuffs.Count; i++)
        {
            if (debuffs.ElementAt(i).Value == false)
            {
                completed = false;
            }
        }

        if (completed)
        {
            return "You win. There are no more debuffs.";
        }
        else
        {
            while (debuff == null)
            {
                KeyValuePair<string, bool> t = debuffs.ElementAt(UnityEngine.Random.Range(0, debuffs.Count));

                if (!t.Value)
                {
                    debuff = t.Key;
                    debuffs[t.Key] = true;
                }
            }

            return debuff;
        }
    }

    public void LoopGame(Rigidbody rb, Transform middle)
    {
        if (looping) return;

        looping = true;
        Transform player_transform = rb.transform;

        rb.isKinematic = true;
        player_transform.DOScale(Vector3.zero, 0.5f);
        player_transform.DOMove(middle.position, 0.3f);

        Debug.Log("LSC is: " + lsc);

        lsc.FakeLSC(lsc.original, delegate {patchnote_anim.Play("NewDebuff"); });

        camera_controller.ChangeState(CameraState.Frozen);
        camera_controller.transform.DOMove(middle.position / Time.timeScale, 2f);

        debuff_text.text = SelectRandomDebuff();
    }
}
