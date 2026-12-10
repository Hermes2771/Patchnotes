using UnityEngine;

public class IntroCode : MonoBehaviour
{
    [SerializeField] bool can_load = false;
    [SerializeField] private LoadingScreenCore lsc;


    void Update()
    {
        if (Input.anyKeyDown && can_load)
        {
            Debug.Log("Pressed!");
            can_load = false;
            lsc.LoadScene("GameScene");
        }
    }

    public void AllowKeypress()
    {
        Debug.Log("Invoking!");
        can_load = true;
    }
}
