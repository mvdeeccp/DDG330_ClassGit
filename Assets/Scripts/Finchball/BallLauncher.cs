using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private Transform _directionIndicator;

    [Header("Launch Settings")]
    [SerializeField] private float _minPower = 5f;
    [SerializeField] private float _maxPower = 20f;
    [SerializeField] private float _chargeSpeed = 2f;

    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _moveLimit = 5f;

    [Header("Sway Settings")]
    [SerializeField] private float _swayAngle = 30f;
    [SerializeField] private float _swaySpeed = 2f;

    private float _currentPower;
    private bool _isCharging;
    private float _swayTimer;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleSway();
        HandleInput();
    }

    private void HandleMovement()
    {
        float moveInput = 0f;
        if (Input.GetKey(KeyCode.A)) moveInput = -1f;
        if (Input.GetKey(KeyCode.D)) moveInput = 1f;

        Vector3 pos = transform.position;
        pos.x += moveInput * _moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -_moveLimit, _moveLimit);
        transform.position = pos;
    }

    private void HandleSway()
    {
        _swayTimer += Time.deltaTime * _swaySpeed;

        float angle = Mathf.Sin(_swayTimer) * _swayAngle;

        transform.rotation = Quaternion.Euler(0f, angle, 0f);

        if (_directionIndicator != null)
            _directionIndicator.rotation = transform.rotation;
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _isCharging = true;
            _currentPower = _minPower;
        }

        if (_isCharging)
        {
            _currentPower += _chargeSpeed * Time.deltaTime;
            _currentPower = Mathf.Clamp(_currentPower, _minPower, _maxPower);

            float normalized = (_currentPower - _minPower) / (_maxPower - _minPower);
            UIManager.Instance.UpdatePower(normalized);
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            LaunchBall();
            _isCharging = false;
            UIManager.Instance.UpdatePower(0f);
        }
    }

    private void LaunchBall()
    {
        GameObject ballObj = Instantiate(_ballPrefab, _launchPoint.position, Quaternion.identity);
        Rigidbody rb = ballObj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 launchDir = _launchPoint.forward;
            rb.AddForce(launchDir * _currentPower, ForceMode.Impulse);
        }
    }
}
