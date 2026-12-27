using UnityEngine;

[ExecuteAlways]
public class WindAndInteractionController : MonoBehaviour
{
    [Header("Variables de Viento")]
    [Range(0f, 3f)] public float windStrength = 0.5f;
    public Vector2 windDirection = new Vector2(1f, 0f);
    [Range(0f, 5f)] public float windSpeed = 1.0f;
    [Range(0.01f, 2f)] public float windTurbulence = 0.15f;

    [Header("Interacción con Esfera")]
    public Transform interactionSphere;
    [Range(0f, 5f)] public float interactionStrength = 1.5f;
    [Range(0.1f, 10f)] public float interactionRadius = 2.0f;
    [Min(0.05f)] public float recoveryTime = 1.5f;

    private Vector3 _lastSpherePosition;
    private float _currentInteractionWeight = 0f;
    private bool _initialized = false;

    private static readonly int WindStrengthID = Shader.PropertyToID("_WindStrength");
    private static readonly int WindDirectionID = Shader.PropertyToID("_WindDirection");
    private static readonly int WindSpeedID = Shader.PropertyToID("_WindSpeed");
    private static readonly int WindTurbulenceID = Shader.PropertyToID("_WindTurbulence");
    private static readonly int InteractionPosID = Shader.PropertyToID("_InteractionPosition");
    private static readonly int InteractionRadiusID = Shader.PropertyToID("_InteractionRadius");
    private static readonly int InteractionStrengthID = Shader.PropertyToID("_InteractionStrength");

    void OnEnable()
    {
        if (interactionSphere != null)
        {
            _lastSpherePosition = interactionSphere.position;
            _initialized = true;
        }
    }

    void Update()
    {
        // 1. Enviar variables globales de viento
        Vector2 dir = windDirection.sqrMagnitude > 0.0001f ? windDirection.normalized : Vector2.right;
        Shader.SetGlobalFloat(WindStrengthID, windStrength);
        Shader.SetGlobalVector(WindDirectionID, new Vector4(dir.x, 0f, dir.y, 0f));
        Shader.SetGlobalFloat(WindSpeedID, windSpeed);
        Shader.SetGlobalFloat(WindTurbulenceID, windTurbulence);

        // 2. Enviar posición, radio y fuerza con recuperación al detenerse
        if (interactionSphere != null)
        {
            if (!_initialized)
            {
                _lastSpherePosition = interactionSphere.position;
                _initialized = true;
            }

            float movedDistance = Vector3.Distance(interactionSphere.position, _lastSpherePosition);
            float dt = Application.isPlaying ? Time.deltaTime : 0.016f;

            if (movedDistance > 0.0005f)
            {
                // Al moverse la esfera, la fuerza de empuje está al 100%
                _currentInteractionWeight = 1f;
            }
            else
            {
                // Si la esfera no se mueve, la hierba se recupera en recoveryTime segundos
                _currentInteractionWeight = Mathf.MoveTowards(
                    _currentInteractionWeight,
                    0f,
                    dt / Mathf.Max(recoveryTime, 0.05f)
                );
            }

            _lastSpherePosition = interactionSphere.position;

            Shader.SetGlobalVector(InteractionPosID, interactionSphere.position);
            Shader.SetGlobalFloat(InteractionRadiusID, interactionRadius);
            Shader.SetGlobalFloat(InteractionStrengthID, interactionStrength * _currentInteractionWeight);
        }
        else
        {
            Shader.SetGlobalFloat(InteractionStrengthID, 0f);
        }
    }

    // Muestra una esfera amarilla de guía en la escena para ver el radio
    void OnDrawGizmosSelected()
    {
        if (interactionSphere != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(interactionSphere.position, interactionRadius);
        }
    }
}