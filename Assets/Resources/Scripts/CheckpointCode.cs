using UnityEngine;

public class CheckpointCode : MonoBehaviour
{
    [SerializeField] private int count;
    [SerializeField] private Transform safe_pos;
    [SerializeField] LevelHandler level_handler;

    [Header("Component References")]
    [SerializeField] private MeshRenderer this_renderer;
    [SerializeField] private Material default_material;
    [SerializeField] private Material unlock_material;
    [SerializeField] private ParticleSystem capture_particles;

    [Header("Checks")]
    [SerializeField] bool is_end;
    [SerializeField] private Transform middle;


    void OnTriggerEnter(Collider other)
    {
        if (!is_end)
        {
            bool unlocked = level_handler.UpdateCheckpoint(count, this);

            if (unlocked)
            {
                this_renderer.material = unlock_material;
                capture_particles.Play();
            }
        }
        else
        {
            level_handler.LoopGame(other.transform.root.GetComponent<Rigidbody>(), middle);
        }
    }

    public void Disable()
    {
        this_renderer.material = default_material;
    }

    public void TeleportToCheckpoint(Rigidbody rb)
    {
        rb.position = safe_pos.position;
    }
}
