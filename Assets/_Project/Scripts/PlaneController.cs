using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;


public enum GameState
{
    Idle,
    Flying,
    Landed
}

public class PlaneController : MonoBehaviour
{
    [Header("Level of Upgrades (Persistent)")]
    public int _launchPowerLevel = 1;
    public int _glideLevel = 1;
    public int _offlineEarningsLevel = 1;

    [Header("Base Cost Configuration")]
    private int _baseCostPower = 10;
    private int _baseCostGlide = 15;
    private int _baseCostOffline = 20;
    private float _costExponent = 1.5f;

    [Header("States and multipliers")]
    public float GravityMultiplier = 1f;
    public GameState CurrentState = GameState.Idle;

    [Header("UI Settings")]
    public float PowerMeterSpeed = 250f;

    [Header("Visual ref")]
    public Transform PlaneMesh;

    [Header("Player progress")]
    private int _playerLevel = 1;
    private const float _distancePerLevel = 500f;


    // --- Public getters for UI ---
    public float GetRawPower() => _currentPower;
    public float GetDistance() => _currentDistance;
    public float GetHighScore() => _highScore;
    public int GetWallet() => _totalWallet;

    public int GetCostPower() => Mathf.RoundToInt(_baseCostPower * Mathf.Pow(_launchPowerLevel, _costExponent));
    public int GetCostGlide() => Mathf.RoundToInt(_baseCostGlide * Mathf.Pow(_glideLevel, _costExponent));
    public int GetCostOffline() => Mathf.RoundToInt(_baseCostOffline * Mathf.Pow(_offlineEarningsLevel, _costExponent));

    public int GetPowerLevel() => _launchPowerLevel;
    public int GetGlideLevel() => _glideLevel;
    public int GetOfflineLevel() => _offlineEarningsLevel;
    public int GetLastRewardEarned() => _lastRewardEarned;
    public int GetOfflineEarnings() => _offlineEarningsClaimed;
    public int GetPlayerLevel() => _playerLevel;

    public float GetCurrentLevelTargetDistance()
    {
        return _playerLevel * _distancePerLevel;
    }

    public float GetPreviousLevelTargetDistance()
    {
        return (_playerLevel - 1) * _distancePerLevel;
    }

    // --- Internal constants ---
    private const float _baseLaunchPower = 2f;
    private float _currentForwardSpeed;
    private const float _turnSpeed = 45f;
    private const float _maxPitchAngle = 10f;
    private const float _maxRollAngle = 5f;
    private const float _rotationSmoothness = 5f;
    private const float _baseGravity = 9.81f;
    private float _speedDecayRate = 0.6f;

    private Rigidbody _rb;
    private float _horizontalInput;
    private float _currentPower;
    private float _currentYaw;

    // Save initial click position for mouse input
    private Vector3 _startMousePosition;

    private bool _canSteer = false;

    // Initial position and rotation for resetting the plane after landing
    private Vector3 _initialPosition;
    private Quaternion _initialRotation;
    private Vector3 _meshInitialPosition;
    private Quaternion _meshInitialRotation;

    // Distance metrics
    private float _currentDistance = 0f;
    private float _highScore = 0f;
    private Vector3 _lastFramePosition;

    // Economy variables
    private int _totalWallet = 0;
    private int _lastRewardEarned = 0;
    private int _offlineEarningsClaimed = 0;

    private float _geyserGravityPenalty = 1f;

    private float _powerBoostTimer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        //We make it kinematic at the beginning so it doesn't fall while it's on the launcher
        _rb.isKinematic = true;
        _currentYaw = transform.eulerAngles.y;

        // Save initial position and rotation
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
        if (PlaneMesh != null)
        {
            _meshInitialPosition = PlaneMesh.localPosition;
            _meshInitialRotation = PlaneMesh.localRotation;
        }

        //Load persistent high score
        _highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        // Load persistent wallet
        _totalWallet = PlayerPrefs.GetInt("TotalWallet", 0);

        // Upgrades levels
        _launchPowerLevel = PlayerPrefs.GetInt("LaunchPowerLevel", 1);
        _glideLevel = PlayerPrefs.GetInt("GlideLevel", 1);
        _offlineEarningsLevel = PlayerPrefs.GetInt("OfflineEarningsLevel", 1);
        _playerLevel = PlayerPrefs.GetInt("PlayerLevel", 1);

        CheckOfflineEarnings();
    }

    // Update is called once per frame
    void Update()
    {
        // 1. Launch phase (Idle)
        if (CurrentState == GameState.Idle)
        {
            _currentPower = Mathf.PingPong(Time.time * PowerMeterSpeed, 99f) + 1f;

            // Detect the initial click (GetMouseButtonDown only runs on the frame you click)
            if (Input.GetMouseButtonDown(0))
            {
                if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    // Clicked on UI, ignore
                    return;
                }
                LaunchPlane(_currentPower);
            }

            // Return here to prevent processing flying input while still in Idle state
            return;
        }

        // 2. Flying phase (Flying)
        if (CurrentState == GameState.Flying)
        {
            // Calculate distance traveled
            if (!_canSteer)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    _canSteer = true;
                }
                return;
            }
            // Capture the forward movement.
            // For mouse, we will calculate the difference in position on the X-axis.
            if (Input.GetMouseButtonDown(0))
            {
                _startMousePosition = Input.mousePosition;
            }
            else if(Input.GetMouseButton(0))
            { 
                float deltaX = Input.mousePosition.x - _startMousePosition.x;

                // Input.Getaxis("Mouse X") gives us the direction of the mouse movement.
                _horizontalInput = Mathf.Clamp(deltaX / (Screen.width / 3f), -1f, 1f);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _horizontalInput = 0f;
            }
        }

        // 3. Landed phase (Landed)
        if (CurrentState == GameState.Landed) return;
    }

    void FixedUpdate()
    {
        if (CurrentState != GameState.Flying) return;

        //1. Odometer calculation
        float frameDeltaDistance = Vector3.Distance(transform.position, _lastFramePosition);
        _currentDistance += frameDeltaDistance;
        _lastFramePosition = transform.position;

        // 2. Calculate rotation (PITCH, YAW and ROLL)
        _currentYaw += _horizontalInput * _turnSpeed * Time.fixedDeltaTime;
        Quaternion parentTargetRotation = Quaternion.Euler(0f, _currentYaw, 0f);
        _rb.MoveRotation(parentTargetRotation);

        // 3. For the mesh rotation, we want to add some dynamic movement to make it feel more alive.
        if (PlaneMesh != null)
        {
            // X axis: wind oscillation
            float windOscillation = Mathf.Sin(Time.time * 2f) * _maxRollAngle;
            float meshX = windOscillation;

            // Y axis: turn direction
            float meshY = 90f + (_horizontalInput * 25f);

            // Z axis: Nose inclination
            float targetPitch = _rb.velocity.y * 2f;
            float meshZ = Mathf.Clamp(-targetPitch, -_maxPitchAngle, _maxPitchAngle);

            Quaternion meshTargetRotation = Quaternion.Euler(meshX, meshY, meshZ);
            PlaneMesh.localRotation = Quaternion.Slerp(PlaneMesh.localRotation, meshTargetRotation, Time.fixedDeltaTime * _rotationSmoothness);
        }

        // 4. Speed boost decay over time
        if (_powerBoostTimer > 0f)
        {
            _powerBoostTimer -= Time.fixedDeltaTime;
        }
        else
        {
            // Apply velocity and gravity
            float gliderDragModifier = Mathf.Max(0.05f, 1f - ((_glideLevel - 1) * 0.04f));
            float activeDecayRate = _speedDecayRate * gliderDragModifier;
            _currentForwardSpeed = Mathf.Max(1.5f, _currentForwardSpeed - (activeDecayRate * Time.fixedDeltaTime));
        }

        // 5. Artificial forward movement
        Vector3 forwardMovement = transform.forward * _currentForwardSpeed;

        // 6. Dynamic gravity system
        float gravityGlideModifier = 1f + (_glideLevel - 1) * 0.02f;
        float currentGravity = _baseGravity / gravityGlideModifier;

        if (_currentForwardSpeed < 5f)
        {
            currentGravity *= 2.2f;
        }

        _rb.velocity = new Vector3(forwardMovement.x, _rb.velocity.y, forwardMovement.z);
        _rb.AddForce(Vector3.down * (currentGravity * GravityMultiplier * _geyserGravityPenalty), ForceMode.Acceleration);
    }

    // This function will be called by the power bar in the UI
    public void LaunchPlane(float rawPower)
    {
        CurrentState = GameState.Flying;
        _rb.isKinematic = false;

        _canSteer = false;

        _currentDistance = 0f;
        _lastFramePosition = transform.position;

        float powerMultiplier = 1f;
        int powerInteger = Mathf.RoundToInt(rawPower);

        if (powerInteger >= 100) powerMultiplier = 2f;
        else powerMultiplier = 1f + ((powerInteger / 10) * 0.1f);

        // Calculate the power modified by the shop level
        float powerModifier = 1f + ((_launchPowerLevel - 1) * 0.14f);
        _currentForwardSpeed = _baseLaunchPower * powerModifier * powerMultiplier;

        _powerBoostTimer = (float)_launchPowerLevel * 0.5f;

        float launchPitch = -18f + (_launchPowerLevel - 1) * 0.05f;
        launchPitch = Mathf.Clamp(launchPitch, -18f, -12f);

        // Force the plane to look forward at the start of the flight to prevent weird angles from the launcher
        transform.rotation = Quaternion.Euler(launchPitch, _currentYaw, 0f);

        // Apply an initial impulse forward and slightly upward
        Vector3 launchForce = transform.forward * _currentForwardSpeed;

        _rb.AddForce(launchForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Only trigger landing logic if we collide while flying
        if (CurrentState == GameState.Flying) EndFlight();
    }

    private void EndFlight()
    {
        CurrentState = GameState.Landed;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.constraints = RigidbodyConstraints.FreezeAll;

        int finalDistance = Mathf.RoundToInt(_currentDistance);

        int oldLevel = _playerLevel;


        if (_currentDistance > _highScore)
        {
            _highScore = _currentDistance;

            // Save the new high score persistently
            PlayerPrefs.SetFloat("HighScore", _highScore);
        }

        CheckPlayerLevelUp();

        if (_playerLevel > oldLevel)
        {
            int levelBonus = Mathf.RoundToInt(2f * _highScore);
            _lastRewardEarned = finalDistance + levelBonus;

            PlayerPrefs.SetInt("HasLevelUpBonus", 1);
        }
        else
        {
            _lastRewardEarned = finalDistance;
            PlayerPrefs.SetInt("HasLevelUpBonus", 0);
        }

        _totalWallet += _lastRewardEarned;
        PlayerPrefs.SetInt("TotalWallet", _totalWallet);
        PlayerPrefs.Save();
    }

    public void ResetGame()
    {
        // 1. Back to Idle state and reset physics
        _rb.constraints = RigidbodyConstraints.None;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        CurrentState = GameState.Idle;
        _rb.isKinematic = true;
        _horizontalInput = 0f;
        _canSteer = false;
        _currentDistance = 0f;
        _currentForwardSpeed = 0f;
        _geyserGravityPenalty = 1f;

        _lastRewardEarned = 0;

        // 2. Teleport to the initial position and rotation
        transform.position = _initialPosition;
        transform.rotation = _initialRotation;

        // Calculate the initial Yaw from the initial rotation to ensure smooth steering after reset
        _currentYaw = _initialRotation.eulerAngles.y;

        if (PlaneMesh != null)
        {
            PlaneMesh.localPosition = _meshInitialPosition;
            PlaneMesh.localRotation = _meshInitialRotation;
        }
    }

    // --- OFFLINE EARNINGS SYSTEM ---
    private void CheckOfflineEarnings()
    {
        if (!PlayerPrefs.HasKey("LastQuitTime")) return;

        string lastQuitString = PlayerPrefs.GetString("LastQuitTime");
        DateTime lastQuitTime = DateTime.Parse(lastQuitString);

        // Calculate the time difference between now and the last quit time
        TimeSpan timePassed = DateTime.Now - lastQuitTime;
        double minutesPassed = timePassed.TotalMinutes;

        if (minutesPassed >= 1)
        {
            // Cap 360 min. max (6h)
            float cappedMinutes = Mathf.Min((float)minutesPassed, 360f);

            // Formula: Each level of Offline generates 2 coins per minute (Lvl 1 = 2 coins/min, Lvl 2 = 4, Lvl 3 = 6...)
            int coinsPerMinute = _offlineEarningsLevel * 2;
            _offlineEarningsClaimed = Mathf.RoundToInt(cappedMinutes * coinsPerMinute);
        }
        else
        {
            _offlineEarningsClaimed = 0;
        }
    }

    public void ClaimOfflineEarnings()
    {
        if (_offlineEarningsClaimed > 0)
        {
            // Add the claimed earnings to the total wallet
            _totalWallet += _offlineEarningsClaimed;
            PlayerPrefs.SetInt("TotalWallet", _totalWallet);

            // Clean the variable to prevent claiming twice
            _offlineEarningsClaimed = 0;

            PlayerPrefs.Save();
        }
    }

    private void OnApplicationQuit()
    {
        // Save the exact quit time to calculate offline earnings later
        PlayerPrefs.SetString("LastQuitTime", DateTime.Now.ToString());
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            PlayerPrefs.SetString("LastQuitTime", DateTime.Now.ToString());
            PlayerPrefs.Save();
        }
    }
    // --- Upgrade cost calculations ---
    public void BuyUpgradePower()
    {
        int cost = GetCostPower();
        if(_totalWallet >= cost && CurrentState == GameState.Idle)
        {
            _totalWallet -= cost;
            _launchPowerLevel++;
            PlayerPrefs.SetInt("LaunchPowerLevel", _launchPowerLevel);
            PlayerPrefs.SetInt("TotalWallet", _totalWallet);
            PlayerPrefs.Save();
            Debug.Log($"[TIENDA] Comprado Power Lvl {_launchPowerLevel}. Coste: {cost}");
        }
    }

    public void BuyUpgradeGlide()
    {
        int cost = GetCostGlide();
        if (_totalWallet >= cost && CurrentState == GameState.Idle)
        {
            _totalWallet -= cost;
            _glideLevel++;
            PlayerPrefs.SetInt("GlideLevel", _glideLevel);
            PlayerPrefs.SetInt("TotalWallet", _totalWallet);
            PlayerPrefs.Save();
            Debug.Log($"[TIENDA] Comprado Glide Lvl {_glideLevel}. Coste: {cost}");
        }
    }

    public void BuyUpgradeOffline()
    {
        int cost = GetCostOffline();
        if (_totalWallet >= cost && CurrentState == GameState.Idle)
        {
            _totalWallet -= cost;
            _offlineEarningsLevel++;
            PlayerPrefs.SetInt("OfflineEarningsLevel", _offlineEarningsLevel);
            PlayerPrefs.SetInt("TotalWallet", _totalWallet);
            PlayerPrefs.Save();
            Debug.Log($"[TIENDA] Comprado Offline Lvl {_offlineEarningsLevel}. Coste: {cost}");
        }
    }

    // --- MÉTODO PÚBLICO PARA LOS GÉISERES DE VIENTO ---
    public void ApplyGeyserBoost(float boostAmount)
    {
        if (CurrentState == GameState.Flying)
        {
            _currentForwardSpeed += boostAmount;

            _currentForwardSpeed = Mathf.Min(_currentForwardSpeed, 40f);

            _geyserGravityPenalty *= 1.5f;
        }
    }

    public void CheckPlayerLevelUp()
    {
        float currentTarget = GetCurrentLevelTargetDistance();

        while (_highScore >= currentTarget)
        {
            _playerLevel++;
            currentTarget = GetCurrentLevelTargetDistance();

            PlayerPrefs.SetInt("PlayerLevel", _playerLevel);
            Debug.Log($"¡SUBIDA DE NIVEL! Ahora eres Nivel: {_playerLevel}");
        }
        PlayerPrefs.Save();
    }
}
