using System;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform target;

    private Vector3 _originalDelta;
    public float catchupSpeed = 2f;

    private void Awake()
    {
        _originalDelta = target.position - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        var x =  Mathf.Lerp(transform.position.x, target.position.x - _originalDelta.x, Time.deltaTime * catchupSpeed);
        var z = Mathf.Lerp(transform.position.z, target.position.z - _originalDelta.z, Time.deltaTime * catchupSpeed);
        var y = transform.position.y;
        
        transform.SetPositionAndRotation(new Vector3(x, y,z), transform.rotation);
    }
}
