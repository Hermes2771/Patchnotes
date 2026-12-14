using UnityEngine;
using System.Collections.Generic;
using System;


public class UpdateHandler : MonoBehaviour
{
    public List<Action> updates = new List<Action>();
    public List<Action> fixed_updates = new List<Action>();

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Update()
    {
        for (int i = 0; i < updates.Count; i++)
        {
            updates[i].Invoke();
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < fixed_updates.Count; i++)
        {
            fixed_updates[i].Invoke();
        }
    }

    public void RegisterUpdate(Action action)
    {
        updates.Add(action);
    }

    public void DeregisterUpdate(Action action)
    {
        updates.Remove(action);
    }

    public void RegisterFUpdate(Action action)
    {
        fixed_updates.Add(action);
    }

    public void DeregisterFUpdate(Action action)
    {
        fixed_updates.Remove(action);
    }
}
