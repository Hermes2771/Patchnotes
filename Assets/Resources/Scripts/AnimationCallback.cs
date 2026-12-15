using UnityEngine;
using UnityEngine.Events;
public class AnimationCallback : MonoBehaviour
{
    public UnityEvent on_finish;
    public UnityEvent on_inter;


    public void InvokeFinish()
    {
        on_finish.Invoke();
    }

    public void InvokeIntermediate()
    {
        on_inter.Invoke();
    }
}
