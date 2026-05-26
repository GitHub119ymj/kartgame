// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

public class carMovement : MonoBehaviour, IVehicleController
{
    private IVehicleInput inputProvider;
    private PowerUpEffectManager effectManager;
    private Rigidbody rb;
    private float runtimeMotorForce;

    [Header("Vehicle Config (optional, overrides inspector defaults)")]
    public VehicleConfig config;
    public float maxSteerAngle = 15;
    public float motorForce = 500;

    [Header("Wheel References")]
    public WheelCollider frontDriverW, frontPassengerW;
    public WheelCollider rearDriverW, rearPassengerW;
    public Transform frontDriverT, frontPassengerT;
    public Transform rearDriverT, rearPassengerT;

    private float m_horizontalInput;
    private float m_verticalInput;

    // IVehicleController implementation
    public float MotorForce
    {
        get => runtimeMotorForce;
        set => runtimeMotorForce = value;
    }

    public float MaxSteerAngle => config != null ? config.maxSteerAngle : maxSteerAngle;

    public float CurrentSpeed => rb != null ? rb.velocity.magnitude : 0f;

    private void Start()
    {
        inputProvider = new KeyboardInput();
        effectManager = GetComponent<PowerUpEffectManager>();
        rb = GetComponent<Rigidbody>();
        runtimeMotorForce = config != null ? config.motorForce : motorForce;
    }

    private void FixedUpdate()
    {
        ReadInput();
        VehiclePhysics.Steer(m_horizontalInput, MaxSteerAngle, frontDriverW, frontPassengerW);
        VehiclePhysics.Accelerate(m_verticalInput, MotorForce, frontDriverW, frontPassengerW);
        VehiclePhysics.UpdateWheelPoses(
            frontDriverW, frontDriverT, frontPassengerW, frontPassengerT,
            rearDriverW, rearDriverT, rearPassengerW, rearPassengerT);
    }

    private void ReadInput()
    {
        if (effectManager != null && effectManager.IsEffectActive(PowerUpType.YellowSpin))
        {
            m_horizontalInput = 0;
            m_verticalInput = 0;
            return;
        }

        m_horizontalInput = inputProvider.Horizontal;
        m_verticalInput = inputProvider.Vertical;

        if (effectManager != null && effectManager.IsEffectActive(PowerUpType.BlueReverse))
        {
            m_horizontalInput = -m_horizontalInput;
            m_verticalInput = -m_verticalInput;
        }
    }

    /// <summary>
    /// Allows runtime input source switching (e.g., from keyboard to gamepad or AI).
    /// </summary>
    public void SetInputProvider(IVehicleInput provider)
    {
        inputProvider = provider;
    }
}
