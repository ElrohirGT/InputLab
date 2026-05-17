using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float originalSeconds;
    public float remainingSeconds;
    
    public bool IsDone => remainingSeconds <= 0f;

    public void Init(float seconds)
    {
        originalSeconds = seconds;
        remainingSeconds = seconds;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        remainingSeconds = originalSeconds;
    }

    // Update is called once per frame
    void Update()
    {
        if (IsDone) return;
        remainingSeconds -= Time.deltaTime;
    }

    public void Restart()
    {
        remainingSeconds = originalSeconds;
    }
}
