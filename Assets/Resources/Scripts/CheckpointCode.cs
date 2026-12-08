using UnityEngine;

public class CheckpointCode : MonoBehaviour
{
    [SerializeField] private int count;
    [SerializeField] private Transform safe_pos;

    [Header("Component References")]
    [SerializeField] private MeshRenderer this_renderer;
    [SerializeField] private Material unlock_material;

    [Header("Checks")]
    [SerializeField] bool is_end;
    [SerializeField] private Transform middle;

    void OnTriggerEnter(Collider other)
    {
        if (!is_end)
        {
            bool unlocked = GameObject.FindAnyObjectByType<LevelHandler>().UpdateCheckpoint(count, this);

            if (unlocked)
            {
                this_renderer.material = unlock_material;
            }
        }
        else
        {
            GameObject.FindAnyObjectByType<LevelHandler>().LoopGame(other.transform.root.GetComponent<Rigidbody>(), middle);
        }
    }

    public void TeleportToCheckpoint(Rigidbody rb)
    {
        rb.position = safe_pos.position;
    }
}
