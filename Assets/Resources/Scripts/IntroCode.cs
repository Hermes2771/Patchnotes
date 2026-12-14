using UnityEngine;
using UnityEngine.InputSystem;

public class IntroCode : MonoBehaviour
{
    [SerializeField] bool can_load = false;
    [SerializeField] private LoadingScreenCore lsc;


    void Update()
    {
        if (can_load)
        {
            Debug.Log("Can press!");

            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                can_load = false;
                lsc.LoadScene("GameScene");
            }
        }
    }

    public void AllowKeypress()
    {
        can_load = true;
    }
}
