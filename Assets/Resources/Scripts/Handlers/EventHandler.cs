using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System;

public class EventHandler : MonoBehaviour
{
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
        debuff_relations.Add("SuperScary [SEIZURE-WARNING]", delegate {level_handler.scary = true;});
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

        for (int i = 0; i < debuff_relations.Count; i++)
        {
            KeyValuePair<string, bool> t = debuffs.ElementAt(i);

            if (t.Value)
            {
                list += t.Key + "\n";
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
