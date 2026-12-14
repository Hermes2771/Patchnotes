using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Events;

using TMPro;
using DG.Tweening;

using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem.Utilities;

/// <summary>
/// TO DO
/// </summary>

public class LevelHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text lives_label;


    [Header("Checkpoint")]
    [SerializeField] private int curr_checkpoint;
    [SerializeField] private List<CheckpointCode> checkpoints = new List<CheckpointCode>();
    CheckpointCode checkpoint_data;

    [Header("Events")]
    public UnityEvent on_start = new UnityEvent();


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
    int difficulty = 0;
    [SerializeField] bool scary = false;


    [Header("UI")]
    [SerializeField] private Transform canvas; // Main canvas for all UI
    [SerializeField] Animator jumpscare_anim;


    [Header("VFX")]
    [SerializeField] private Volume main_volume;
    ColorAdjustments color_adj;
    Vignette vignette;


    [Header("Player Data")]
    PlayerClass player_class = new PlayerClass(Vector3.one, 0.6f, 17f, 3, 3);
    Vector3 origin;


    [Header("Debuffs")]
    [SerializeField] private Transform extra_lava;
    [SerializeField] private Animator lava_wall;
    Dictionary<string, bool> debuffs = new Dictionary<string, bool>()
    {
        {"DoubleGravity", false},
        {"NoCheckpoints", false},
        {"5xSimulationSpeed", false},
        {"SuperZoom", false},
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
        origin = player_core.transform.position;
        lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
        settings_handler = GameObject.FindAnyObjectByType<SettingsHandler>();

        ResetGame();
        ResetSceneDependents();
        RegisterDebuffs();
        UpdateLives();

        InputSystem.onAnyButtonPress.Call(control => { InputResetGame(); });

        UpdateHandler update_handler = GameObject.FindAnyObjectByType<UpdateHandler>();
        update_handler.RegisterUpdate(AttemptJumpscare);
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(GetGraphics());
    }

    void RegisterDebuffs()
    {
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
        debuff_relations.Add("LookBehindYou", LavaWall);
    }


    IEnumerator GetGraphics()
    {
        if (!main_volume.profile.TryGet(out color_adj) || !main_volume.profile.TryGet(out vignette))
        {
            yield return new WaitForSeconds(0.3f);
            yield return StartCoroutine(GetGraphics());
            yield break;
        }

        color_adj.active = false;
        vignette.active = false;

        yield return new WaitForSeconds(2f); // Allow extra time for loading
        lsc.BeginFade();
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

    void LavaWall()
    {
        lava_wall.gameObject.SetActive(true); on_start.AddListener(delegate {lava_wall.Play("LavaWall");});
        on_start.AddListener(delegate {lava_wall.Play("LavaWall");});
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


    void IncreaseSimSpeed()
    {
        Time.timeScale = 5f;
        player_class.bonus_speed += 1f;
    }

    void IncreaseGravity()
    {
        Physics.gravity = new Vector3(0, -13.6f, 0);
    }


    /// <summary>
    /// Checks for user inputs and then resets the game if any key is pressed
    /// <para> Only runs when the player is in the new debuff screen </para<
    /// </summary>
    void InputResetGame()
    {
        if (attempt_reset)
        {
            attempt_reset = false;

            patchnote_anim.Play("DisableNotes");
            lsc.FakeLSC(lsc.transparent, null);

            on_start.Invoke();
        }
    }

    IEnumerator DelayAction(UnityAction action, float delay)
    {
        yield return new WaitForSeconds(delay);

        try
        {
            action.Invoke();
        }
        catch (Exception)
        {
            Debug.Log("Error occured in DelayAction, LevelHandler.");
        }
    }

    /// <summary>
    /// Roll a random number and jumpscare the player if in a certain range
    /// </summary>
    void AttemptJumpscare()
    {
        if (settings_handler.can_scare && scary)
        {
            float chance = 1f;
            float rand = UnityEngine.Random.Range(0f, 100f);

            if (rand < chance)
            {
                CreateJumpscare();
            }
        }
    }

    /// <summary>
    /// Creates a jumpscare (canvas) and runs its animations
    /// </summary>
    void CreateJumpscare()
    {
        Animator jumpscare = Instantiate(jumpscare_anim);
        jumpscare.transform.SetParent(canvas);
        audio_player.PlaySFX(Camera.main.transform.position, "Cough");
    }

    /// <summary>
    /// Allow the game to reset
    /// <para> Ran in an animation event. Do not delete. </para>
    /// </summary>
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
        lives_label.text = "Lives: " + player_class.lives.ToString();
    }

    public bool UpdateCheckpoint(int new_count, CheckpointCode point)
    {
        if (new_count > curr_checkpoint)
        {
            curr_checkpoint = new_count;
            checkpoint_data = point;
            return true;
        }

        return false;
    }

    public void SubtractLife(int damage)
    {
        player_class.lives -= damage;
        audio_player.PlaySFX(Camera.main.transform.position, "LoseLife");
        player_core.player_rb.linearVelocity = Vector3.zero;
        

        if (player_class.lives > 0)
        {
            UpdateLives();

            if (curr_checkpoint > 0)
            {
                checkpoint_data.TeleportToCheckpoint(player_core.player_rb);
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


    /// <summary>
    /// Resets the game.
    /// <para> Resets all checkpoints, sets player position back to start, updates lives. </para>
    /// </summary>
    void ResetGame()
    {
        curr_checkpoint = 0;
        checkpoint_data = null;

        for (int i = 0; i < checkpoints.Count; i++)
        {
            checkpoints[i].Disable();
        }

        player_core.ResetToStart(origin);
        player_core.player_rb.isKinematic = false;

        player_class.UpdatePlayerStats(player_core);
        camera_controller.ChangeState(CameraState.Tracking);
        UpdateLives();
    }

    /// <summary>
    /// Selects a random debuff. Ran in the patchnotes screen.
    /// <para> Selects a random debuff; checks if it is available and restarts the game. Otherwise, repeat until available. </para>
    /// </summary>
    /// <returns></returns>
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
                    if (difficulty < 2 && (t.Key == "SuperScary [SEIZURE-WARNING]" || t.Key == "LookBehindYou") ) continue;

                    debuff = t.Key;
                    debuffs[t.Key] = true;
                }
            }

            return debuff;
        }
    }

    /// <summary>
    /// Allows the game to loop through debuffs / restart
    /// <para> Plays player animations & UI Animations</para>
    /// <para> Selects a random debuff, secretly resets the game behind player view. </para>
    /// </summary>
    /// <param name="rb"></param>
    /// <param name="middle"></param>
    public void LoopGame(Rigidbody rb, Transform middle)
    {
        if (rb.isKinematic) return;

        Transform player_transform = rb.transform;
        GetPreviousDebuffs();

        rb.isKinematic = true;
        player_transform.DOScale(Vector3.zero, 0.5f);
        player_transform.DOMove(middle.position, 0.3f);

        lsc.FakeLSC(lsc.original, delegate {patchnote_anim.Play("NewDebuff"); });

        camera_controller.ChangeState(CameraState.Frozen);
        camera_controller.transform.DOMove(middle.position / Time.timeScale, 2f);

        difficulty++; // Increment difficulty so harder debuffs are available.
        debuff_text.text = SelectRandomDebuff(); // Selects a random debuff
        StartCoroutine(DelayAction(ResetGame, 1.5f)); // Delay, otherwise overrided by animation.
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
