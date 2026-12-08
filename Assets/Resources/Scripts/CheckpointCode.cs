using Unity.VisualScripting;
using UnityEngine;

public class CheckpointCode : MonoBehaviour
{
    [SerializeField] private int count;
    [SerializeField] private Transform safe_pos;

    void OnTriggerEnter(Collider other)
    {
        GameObject.FindAnyObjectByType<LevelHandler>().UpdateCheckpoint(count, this);
    }

    public void TeleportToCheckpoint(Rigidbody rb)
    {
        rb.position = safe_pos.position;
    }
}
