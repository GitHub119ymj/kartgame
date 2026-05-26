// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class carAIMovement : Agent, IVehicleController
{
    private AIInput aiInput;
    private IVehicleInput inputProvider;
    private PowerUpEffectManager effectManager;
    private Rigidbody rb;
    private float runtimeMotorForce;
    private float baseMotorForce;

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

    public override void Initialize()
    {
        base.Initialize();
        aiInput = new AIInput();
        inputProvider = aiInput;
        rb = GetComponent<Rigidbody>();
        effectManager = GetComponent<PowerUpEffectManager>();
        baseMotorForce = config != null ? config.motorForce : motorForce;
        runtimeMotorForce = baseMotorForce;
    }

    private void Start()
    {
        if (aiInput == null)
        {
            aiInput = new AIInput();
            inputProvider = aiInput;
        }
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (effectManager == null) effectManager = GetComponent<PowerUpEffectManager>();
        baseMotorForce = config != null ? config.motorForce : motorForce;
        runtimeMotorForce = baseMotorForce;
    }

    public override void OnEpisodeBegin()
    {
        base.OnEpisodeBegin();
        runtimeMotorForce = baseMotorForce;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Subclass and override to add custom observations for training
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        aiInput.Horizontal = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        aiInput.Vertical = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        actionsOut.ContinuousActions.Array[0] = Input.GetAxis("Horizontal");
        actionsOut.ContinuousActions.Array[1] = -Input.GetAxis("Vertical");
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
    /// Allows runtime input source switching (e.g., from AI to keyboard).
    /// </summary>
    public void SetInputProvider(IVehicleInput provider)
    {
        inputProvider = provider ?? aiInput;
    }
}
