using UnityEngine;
using DG.Tweening;
public enum CameraState {None, Frozen, Tracking};
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private CameraState cam_state;

    [Header("Settings")]
    [SerializeField] private float move_speed;
    [SerializeField] private float turn_speed;
    [SerializeField] private Vector3 offset;

    void LateUpdate()
    {
        if (cam_state == CameraState.Tracking)
        {
            TrackPlayer();
        }
    }

    void TrackPlayer()
    {
        transform.DOMove(target.position + offset, move_speed);
        transform.DOLookAt(target.position, turn_speed);
    }

    public void ChangeState(CameraState new_state)
    {
        cam_state = new_state;
    }
}
