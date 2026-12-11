using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using DG.Tweening;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class LevelHandler : MonoBehaviour
{
    [SerializeField] private int lives;
    [SerializeField] private TMP_Text lives_label;
    Vector3 default_size = Vector3.one;

    [Header("Checkpoint")]
    [SerializeField] private int checkpoint;
    [SerializeField] private List<CheckpointCode> checkpoints = new List<CheckpointCode>();
    CheckpointCode curr_checkpoint;

    [Header("Component References")]
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private AudioPlayer audio_player;
    [SerializeField] private CameraController camera_controller;
    SettingsHandler settings_handler;
    LoadingScreenCore lsc;

    [Header("Patchnote UI")]
    [SerializeField] private Animator patchnote_anim;
    [SerializeField] private TMP_Text debuff_text;
    [SerializeField] private TMP_Text debuffs_list;
    [SerializeField] bool attempt_reset = false;
    bool looping = false;
    int difficulty = 0;
    [SerializeField] bool scary = false;

    Vector3 start_pos;
    [SerializeField] Animator jumpscare_anim;
    [SerializeField] private Transform canvas;

    [Header("VFX")]
    [SerializeField] private Volume main_volume;
    ColorAdjustments color_adj;
    Vignette vignette;

    [Header("Debuffs")]
    [SerializeField] private Transform extra_lava;
    [SerializeField] private Animator lava_wall;
    Dictionary<string, bool> debuffs = new Dictionary<string, bool>()
    {
        {"DoubleGravity", false},
        {"NoCheckpoints", false},
        {"5xSimulationSpeed", false},
        {"SuperZoom", false},
        {"SuperMassive", false},
        {"SuperScary [SEIZURE-WARNING]", false},
        {"Grayscale", false},
        {"TunnelVision", false},
        {"SuperBouncy", false},
        {"SuperSlippery", false},
        {"DoYouLikeLava?", false},
        {"LookBehindYou", false}
    };

    Dictionary<string, Action> debuff_relations = new Dictionary<string, Action>();
    [SerializeField] private PhysicsMaterial players_mat;

    void Awake()
    {
        start_pos = player_core.transform.position;
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
        settings_handler = GameObject.FindAnyObjectByType<SettingsHandler>();

        ResetGame();
        ResetSceneDependents();
        RegisterDebuffs();
        UpdateLives();
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(GetGraphics());
    }

    void RegisterDebuffs()
    {
        debuff_relations.Add("SuperMassive", IncreaseScale);
        debuff_relations.Add("SuperScary [SEIZURE-WARNING]", delegate {scary = true;});
        debuff_relations.Add("Grayscale", Grayscale);
        debuff_relations.Add("TunnelVision", TunnelVisionView);
        debuff_relations.Add("SuperSlippery", delegate {ChangeFriction(0f);});
        debuff_relations.Add("DoubleGravity", IncreaseGravity);
        debuff_relations.Add("NoCheckpoints", RemoveCheckpoints);
        debuff_relations.Add("5xSimulationSpeed", IncreaseSimSpeed);
        debuff_relations.Add("SuperZoom", SuperZoom);
        debuff_relations.Add("SuperBouncy", delegate {ChangeBounciness(1f);});
        debuff_relations.Add("DoYouLikeLava?", delegate {extra_lava.gameObject.SetActive(true);});
        debuff_relations.Add("LookBehindYou", delegate {lava_wall.gameObject.SetActive(true); });
    }


    IEnumerator GetGraphics()
    {
        if (!main_volume.profile.TryGet(out color_adj) || !main_volume.profile.TryGet(out vignette))
        {
            GetGraphics();
            yield return new WaitForSeconds(0.3f);
        }
        else
        {
            Debug.Log("VFX references found.");
            color_adj.active = false;
            vignette.active = false;
        }
    }

    void EnableAll()
    {
        for (int i = 0; i < debuffs.Count; i++)
        {
            KeyValuePair<string, bool> t = debuffs.ElementAt(i);
            debuffs[t.Key] = true;
        }
    }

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

    void ChangeFriction(float new_val)
    {
        players_mat.dynamicFriction = new_val;
        players_mat.staticFriction = new_val;
    }

    void ChangeBounciness(float new_val)
    {
        players_mat.bounciness = new_val;
    }


    void IncreaseScale()
    {
        default_size = Vector3.one * 3f;
        player_core.transform.localScale = default_size;

        player_core.dist = 5f;
        player_core.move_speed = 1.5f;
    }

    void IncreaseSimSpeed()
    {
        Time.timeScale = 5f;
    }

    void IncreaseGravity()
    {
        Physics.gravity = new Vector3(0, -13.6f, 0);
    }

    void Update()
    {
        if (Input.anyKeyDown && attempt_reset)
        {
            attempt_reset = false;
            looping = false;

            patchnote_anim.Play("DisableNotes");
            lsc.FakeLSC(lsc.transparent, null);

            ResetGame();

            if (lava_wall.gameObject.activeSelf)
            {
                lava_wall.Play("LavaWall");
            }
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            EnableAll();
            InterpretDebuffs();
        }

        if (settings_handler.can_scare && scary)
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
        attempt_reset = true;
    }


    void Grayscale()
    {
        color_adj.active = true;
    }

    void TunnelVisionView()
    {
        vignette.active = true;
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
            ResetSceneDependents();
            lsc.LoadScene("GameScene");
        }
    }

    void ResetSceneDependents()
    {
        Time.timeScale = 1f;
        Physics.gravity = new Vector3(0, -9.8f, 0);
        ChangeFriction(1f);
        ChangeBounciness(0f);
    }

    void ResetGame()
    {
        checkpoint = 0;
        lives = 3;
        curr_checkpoint = null;

        for (int i = 0; i < checkpoints.Count; i++)
        {
            checkpoints[i].Disable();
        }

        UpdateLives();

        player_core.player_rb.linearVelocity = Vector3.zero;
        player_core.player_rb.position = start_pos;
        player_core.player_rb.isKinematic = false;
        player_core.transform.localScale = default_size;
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
                    if (difficulty < 2 && t.Key == "SuperScary [SEIZURE-WARNING]") continue;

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
        GetPreviousDebuffs();

        rb.isKinematic = true;
        player_transform.DOScale(Vector3.zero, 0.5f);
        player_transform.DOMove(middle.position, 0.3f);

        lsc.FakeLSC(lsc.original, delegate {patchnote_anim.Play("NewDebuff"); });

        camera_controller.ChangeState(CameraState.Frozen);
        camera_controller.transform.DOMove(middle.position / Time.timeScale, 2f);
        difficulty++;

        debuff_text.text = SelectRandomDebuff();
    }

    void GetPreviousDebuffs()
    {
        string list = "";

        for (int i = 0; i < debuff_relations.Count; i++)
        {
            KeyValuePair<string, bool> t = debuffs.ElementAt(i);

            if (t.Value)
            {
                list += t.Key + "\n";
            }
        }

        debuffs_list.text = list;
    }
}
