using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Events;

using TMPro;
using DG.Tweening;

using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem.Utilities;

public class LevelHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text lives_label;

    [Header("Checkpoint")]
    [SerializeField] private int curr_checkpoint;
    public List<CheckpointCode> checkpoints = new List<CheckpointCode>();
    CheckpointCode checkpoint_data;

    [Header("Events")]
    public UnityEvent on_start = new UnityEvent();


    [Header("Component References")]
    [SerializeField] private PlayerCore player_core;
    [SerializeField] private AudioPlayer audio_player;
    [SerializeField] private CameraController camera_controller;
    [SerializeField] private EventHandler event_handler;
    SettingsHandler settings_handler;
    LoadingScreenCore lsc;


    [Header("Patchnote UI")]
    [SerializeField] private Animator patchnote_anim;
    [SerializeField] private TMP_Text debuff_text;
    [SerializeField] private TMP_Text debuffs_list;
    [SerializeField] bool attempt_reset = false;
    int difficulty = 0;
    public bool scary;
    bool given_debuff = false;


    [Header("UI")]
    [SerializeField] private Transform canvas; // Main canvas for all UI
    [SerializeField] Animator jumpscare_anim;


    [Header("VFX")]
    [SerializeField] private Volume main_volume;
    public ColorAdjustments color_adj;
    public Vignette vignette;


    [Header("Player Data")]
    public PlayerClass player_class = new PlayerClass(Vector3.one, 0.6f, 17f, 3, 3);
    Vector3 origin;
    

    void Awake()
    {
        origin = player_core.transform.position;
        
        try
        {
            lsc = GameObject.FindAnyObjectByType<LoadingScreenCore>();
        }
        catch (Exception)
        {
            Debug.Log("Issue getting LSC.");
        }

        try
        {
            settings_handler = GameObject.FindAnyObjectByType<SettingsHandler>();
        }
        catch (Exception)
        {
            Debug.Log("Issue getting settings handler.");
        }

        ResetGame();
        ResetSceneDependents();
        UpdateLives();

        scary = false;

        InputSystem.onAnyButtonPress.Call(control => { InputResetGame(); });
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(GetGraphics());
    }

    IEnumerator GetGraphics()
    {
        Debug.Log("Getting graphics!");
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

    public void RegisterJumpscares()
    {
        GameObject.FindAnyObjectByType<UpdateHandler>().RegisterUpdate(AttemptJumpscare);
    }

    /// <summary>
    /// Checks for user inputs and then resets the game if any key is pressed
    /// <para> Only runs when the player is in the new debuff screen </para<
    /// </summary>
    void InputResetGame()
    {
        if (attempt_reset)
        {
            ResetGame();
            attempt_reset = false;

            patchnote_anim.Play("DisableNotes");
            lsc.FakeLSC(lsc.transparent, null);

            on_start.Invoke();
            given_debuff = false;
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

    public void UpdateDebuffsText(string new_text)
    {
        debuffs_list.text = new_text;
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
        event_handler.ChangeFriction(1f);
        event_handler.ChangeBounciness(0f);
    }


    /// <summary>
    /// Resets the game.
    /// <para> Resets all checkpoints, sets player position back to start, updates lives. </para>
    /// </summary>
    public void ResetGame()
    {
        player_core.ResetToStart(origin);
        
        curr_checkpoint = 0;
        checkpoint_data = null;

        for (int i = 0; i < checkpoints.Count; i++)
        {
            checkpoints[i].Disable();
        }

        player_class.UpdatePlayerStats(player_core);
        camera_controller.ChangeState(CameraState.Tracking);
        UpdateLives();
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
        if (given_debuff) return;
        given_debuff = true; // Debounce

        // Player Animations
        rb.isKinematic = true;
        rb.transform.DOScale(Vector3.zero, 0.5f).SetUpdate(true);
        rb.transform.DOMove(middle.position, 0.3f).SetUpdate(true);

        // Camera Animations
        camera_controller.ChangeState(CameraState.Frozen);
        camera_controller.transform.DOMove(middle.position, 2f).SetUpdate(true);
        lsc.FakeLSC(lsc.original, delegate {patchnote_anim.Play("NewDebuff"); });

        difficulty++; // Increment difficulty so harder debuffs are available.
        event_handler.GetPreviousDebuffs();
        debuff_text.text = event_handler.SelectRandomDebuff(difficulty); // Selects a random debuff
    }
}
