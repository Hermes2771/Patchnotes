using UnityEngine;
using System.Collections;

public class KillBox : MonoBehaviour
{
    bool on_cooldown;
    [SerializeField] private int damage = 1;
    [SerializeField] private LevelHandler level_handler;

    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.GetComponent<Rigidbody>().isKinematic && !on_cooldown)
        {
            on_cooldown = true;
            GameObject.FindAnyObjectByType<LevelHandler>().SubtractLife(damage);
            StartCoroutine(BeginCD());
        }
    }

    IEnumerator BeginCD()
    {
        yield return new WaitForSecondsRealtime(0.4f);
        on_cooldown = false;
    }
}
