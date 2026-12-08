using UnityEngine;
using UnityEngine.Events;
public class AnimationCallback : MonoBehaviour
{
    public UnityEvent on_finish;


    public void InvokeFinish()
    {
        on_finish.Invoke();
    }
}
