using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    public float lifeSeconds = 5f;

    private Timer _lifeTimer;
    private void Awake()
    {
        _lifeTimer = gameObject.AddComponent<Timer>();
        _lifeTimer.Init(lifeSeconds);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);

        if (_lifeTimer.IsDone)
        {
            Destroy(gameObject);
        }
    }
}
