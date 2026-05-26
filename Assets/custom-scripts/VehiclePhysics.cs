using UnityEngine;

/// <summary>
/// Shared vehicle physics utility.
/// Contains the common physics calculations used by all vehicle controllers,
/// eliminating code duplication between player and AI vehicle controllers.
/// </summary>
public static class VehiclePhysics
{
    public static void Steer(float horizontalInput, float maxSteerAngle,
        WheelCollider frontDriverW, WheelCollider frontPassengerW)
    {
        float steeringAngle = maxSteerAngle * horizontalInput;
        frontDriverW.steerAngle = steeringAngle;
        frontPassengerW.steerAngle = steeringAngle;
    }

    public static void Accelerate(float verticalInput, float motorForce,
        WheelCollider frontDriverW, WheelCollider frontPassengerW)
    {
        frontDriverW.motorTorque = verticalInput * motorForce;
        frontPassengerW.motorTorque = verticalInput * motorForce;
    }

    public static void UpdateWheelPoses(
        WheelCollider frontDriverW, Transform frontDriverT,
        WheelCollider frontPassengerW, Transform frontPassengerT,
        WheelCollider rearDriverW, Transform rearDriverT,
        WheelCollider rearPassengerW, Transform rearPassengerT)
    {
        UpdateWheelPose(frontDriverW, frontDriverT);
        UpdateWheelPose(frontPassengerW, frontPassengerT);
        UpdateWheelPose(rearDriverW, rearDriverT);
        UpdateWheelPose(rearPassengerW, rearPassengerT);
    }

    public static void UpdateWheelPose(WheelCollider collider, Transform transform)
    {
        Vector3 pos = transform.position;
        Quaternion quat = transform.rotation;

        collider.GetWorldPose(out pos, out quat);

        transform.position = pos;
        transform.rotation = quat;
    }
}
