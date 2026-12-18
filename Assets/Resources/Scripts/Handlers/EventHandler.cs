using UnityEngine;
using System.Collections.Generic;

public class EventHandler : MonoBehaviour
{
    [Header("Debuffs")]
    [SerializeField] private Transform extra_lava;
    [SerializeField] private Animator lava_wall;

    List<DeveloperEvent> debuffs = new List<DeveloperEvent>();

    [Header("Component References")]
    [SerializeField] private PhysicsMaterial players_mat;
    [SerializeField] private LevelHandler level_handler;

    [Header("Player Component References")]
    [SerializeField] private CameraController camera_controller;

    void Awake()
    {
        RegisterDebuffs();
    }

    void RegisterDebuffs()
    {
        debuffs.Add(new DeveloperEvent("SuperScary", DeveloperEventType.SuperScary, false, delegate {level_handler.scary = true; level_handler.RegisterJumpscares(); }));
        debuffs.Add(new DeveloperEvent("Grayscale", DeveloperEventType.Grayscale, false, Grayscale));
        debuffs.Add(new DeveloperEvent("TunnelVision", DeveloperEventType.TunnelVision, false, TunnelVisionView));
        debuffs.Add(new DeveloperEvent("SuperSlippery", DeveloperEventType.SuperSlippery, false, delegate {ChangeFriction(0f);}));
        debuffs.Add(new DeveloperEvent("DoubleGravity", DeveloperEventType.DoubleGravity, false, IncreaseGravity));
        debuffs.Add(new DeveloperEvent("NoCheckpoints", DeveloperEventType.NoCheckpoints, false, RemoveCheckpoints));
        debuffs.Add(new DeveloperEvent("SuperZoom", DeveloperEventType.SuperZoom, false, SuperZoom));
        debuffs.Add(new DeveloperEvent("5xSimulationSpeed", DeveloperEventType.IncreaseSimulationSpeed, false, IncreaseSimSpeed));
        debuffs.Add(new DeveloperEvent("SuperBouncy", DeveloperEventType.SuperBouncy, false, delegate {ChangeBounciness(1f);}));
        debuffs.Add(new DeveloperEvent("DoYouLikeLava", DeveloperEventType.ExtraLava, false, delegate {extra_lava.gameObject.SetActive(true);}));
        debuffs.Add(new DeveloperEvent("LookBehindYou", DeveloperEventType.LavaWall, false, LavaWall));
    }

    public void InterpretDebuffs()
    {
        for (int i = 0; i < debuffs.Count; i++)
        {
            if (debuffs[i].enabled)
            {
                debuffs[i].action.Invoke();
            }
        }
    }


    void Grayscale()
    {
        level_handler.color_adj.active = true;
    }

    void TunnelVisionView()
    {
        level_handler.vignette.active = true;
    }

    public void GetPreviousDebuffs()
    {
        string list = "";

        for (int i = 0; i < debuffs.Count; i++)
        {

            if (debuffs[i].enabled)
            {
                list += debuffs[i].name + "\n";
            }
        }

       // level_handler.debuffs_list.text = list;
        level_handler.UpdateDebuffsText(list);
    }

    /// <summary>
    /// Selects a random debuff. Ran in the patchnotes screen.
    /// <para> Selects a random debuff; checks if it is available and restarts the game. Otherwise, repeat until available. </para>
    /// </summary>
    /// <returns></returns>
    public string SelectRandomDebuff(int difficulty)
    {
        bool completed = true;
        string debuff = null;

        for (int i = 0; i < debuffs.Count; i++)
        {
            if (!debuffs[i].enabled)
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
                int rand = UnityEngine.Random.Range(0, debuffs.Count);
                DeveloperEvent t = debuffs[rand];

                if (!t.enabled)
                {
                    if (difficulty < 2 && (t.type == DeveloperEventType.SuperScary || t.type == DeveloperEventType.LavaWall) ) continue;
                    debuff = t.name;
                    debuffs[rand].enabled = true;
                }
            }

            return debuff;
        }
    }

    void LavaWall()
    {
        lava_wall.gameObject.SetActive(true); level_handler.on_start.AddListener(delegate {lava_wall.Play("LavaWall");});
        level_handler.on_start.AddListener(delegate {lava_wall.Play("LavaWall");});
    }

    void SuperZoom()
    {
        camera_controller.offset.z = -150f;
    }

    void RemoveCheckpoints()
    {
        var checkpoints = new List<CheckpointCode>(level_handler.checkpoints);

        for (int i = 0; i < checkpoints.Count; i++)
        {
            checkpoints[i].gameObject.SetActive(false);
        }
    }

    public void ChangeFriction(float new_val)
    {
        players_mat.dynamicFriction = new_val;
        players_mat.staticFriction = new_val;
    }

    public void ChangeBounciness(float new_val)
    {
        players_mat.bounciness = new_val;
    }


    void IncreaseSimSpeed()
    {
        Time.timeScale = 5f;
        level_handler.player_class.bonus_speed += 1f;
    }

    void IncreaseGravity()
    {
        Physics.gravity = new Vector3(0, -13.6f, 0);
    }
}
