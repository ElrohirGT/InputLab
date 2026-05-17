using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Car : MonoBehaviour
{
    public float accelForce = 7f;
    public float breakForce = 5f;
    public float steerForce = 1f;
    public float turboForce = 2f;
    public float trickForce = 20f;

    public GameObject bullet;

    private Rigidbody _rg;

    private InputAction _accel;
    private InputAction _steer;
    private InputAction _turbo;
    private InputAction _fire;
    private InputAction _trick;

    public float turboCooldownSecs = 3;
    private Timer _turboTimer;
    
    public float fireCooldownSecs = 0.5f;
    private Timer _fireTimer;
    
    public float trickCoolownSecs = 5;
    private Timer _trickTimer;

    private Timer _groundDetectionTimer;

    private Collider _collider;
    private void Awake()
    {
        _rg = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        
        var map = InputSystem.actions.FindActionMap("Car", true);
        map.Enable();

        _accel = map.FindAction("Acceleration");
        _steer = map.FindAction("Steer");

        _turbo = map.FindAction("Turbo");
        _fire = map.FindAction("Fire");
        _trick = map.FindAction("Trick");

        _turboTimer = gameObject.AddComponent<Timer>();
        _turboTimer.Init(turboCooldownSecs);
        
        _fireTimer = gameObject.AddComponent<Timer>();
        _fireTimer.Init(fireCooldownSecs);
        
        _trickTimer = gameObject.AddComponent<Timer>();
        _trickTimer.Init(trickCoolownSecs);

        _groundDetectionTimer = gameObject.AddComponent<Timer>();
        _groundDetectionTimer.Init(0.5f);
    }

    private bool _wasOnAir;

    private void Update()
    {
        var shouldTurbo = _turbo.IsPressed();
        
        var forceMagnitude = _accel.ReadValue<float>();
        var acc = transform.forward * (accelForce * forceMagnitude);
        if (forceMagnitude < 0)
        {
            acc = transform.forward * (breakForce * forceMagnitude);
        }
        if (shouldTurbo && _turboTimer.IsDone)
        {
            Debug.Log("TURBO!");
            StartCoroutine(Rumble(0, 0.7f, 1));
            acc *= turboForce;
            _turboTimer.Restart();
        }
        _rg.AddForce(acc);

        var steerMagnitude = _steer.ReadValue<Vector2>();
        transform.Rotate(new Vector3(0, steerMagnitude.x * steerForce, 0));

        var shouldFire = _fire.IsPressed();
        if (shouldFire && _fireTimer.IsDone)
        {
            Debug.Log("FIRE!");
            Instantiate(bullet, transform.position + (transform.forward * 2), Quaternion.LookRotation(transform.forward));
            _fireTimer.Restart();
        }
        
        var shouldTrick = _trick.IsPressed();
        if (shouldTrick && _trickTimer.IsDone)
        {
            Debug.Log("TRICK!");
            _rg.AddForce(transform.up * trickForce);
            _trickTimer.Restart();
            _groundDetectionTimer.Restart();
            _wasOnAir = true;
        }
        
        if (_wasOnAir && _groundDetectionTimer.IsDone && IsGrounded())
        {
            StartCoroutine(Rumble(0.7f, 0, 1f));
            _wasOnAir = false;
        }
    }

    private bool IsGrounded() {
        var distToGround = _collider.bounds.extents.y;
        return Physics.Raycast(transform.position, -transform.up, distToGround + 0.1f);
    }

    IEnumerator Rumble(float left, float right, float seconds)
    {
        var gamepad = Gamepad.current;
        if (gamepad is null) yield break;
        
        gamepad.SetMotorSpeeds(left, right);
        yield return new WaitForSecondsRealtime(seconds);
        gamepad.ResetHaptics();
    }
}