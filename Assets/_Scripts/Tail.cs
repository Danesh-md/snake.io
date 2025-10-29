
using UnityEngine;

public class Tail : MonoBehaviour
{
    public Transform networkedOwner;
    public Transform followTransform;

    [SerializeField] private float delayTime = 0.1f;
    [SerializeField] private float distance = 0.3f;
    [SerializeField] private float moveStep = 10f;

    private Vector3 _targetPosition;



    private void Update()
    {
        _targetPosition = followTransform.position - followTransform.forward * distance;
        _targetPosition += (transform.position - _targetPosition) * delayTime;
        _targetPosition.z = 0f;

        transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * moveStep);
    }
    
    // private void Update()
    // {
    //     if (followTransform == null)
    //     {
    //         Debug.LogWarning($"{name} has no followTransform!");
    //         return;
    //     }

    //     Debug.DrawLine(transform.position, followTransform.position, Color.green);

    //     // Position offset behind the follow transform
    //     Vector3 dir = (transform.position - followTransform.position).normalized;
    //     if (dir == Vector3.zero) dir = Vector3.back; // avoid zero division

    //     _targetPosition = followTransform.position + dir * distance;
    //     _targetPosition.z = 0f;

    //     transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * moveStep);
    // }

}
