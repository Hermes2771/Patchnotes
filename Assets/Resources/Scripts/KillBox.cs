using UnityEngine;

public class KillBox : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        GameObject.FindAnyObjectByType<LevelHandler>().SubtractLife();
    }
}
