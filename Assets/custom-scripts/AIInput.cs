/// <summary>
/// AI input provider. Values are set externally by ML-Agents or other AI systems.
/// Defaults to zero; override via Horizontal/Vertical setters.
/// </summary>
public class AIInput : IVehicleInput
{
    public float Horizontal { get; set; }
    public float Vertical { get; set; }
}
