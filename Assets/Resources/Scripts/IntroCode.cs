using UnityEngine;

public class IntroCode : MonoBehaviour
{
    [SerializeField] bool can_load = false;


    void Update()
    {
        if (Input.anyKeyDown && can_load)
        {
            can_load = false;
            GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene("GameScene");
        }
    }

    public void AllowKeypress()
    {
        Debug.Log("Invoking!");
        can_load = true;
    }
}
