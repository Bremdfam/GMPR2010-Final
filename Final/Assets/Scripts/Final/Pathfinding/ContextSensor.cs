using UnityEngine;

[RequireComponent(typeof(AgentContext))]
public class ContextSensor : MonoBehaviour
{
    #region Inspector Variables

    [Header("Movement Detection")]
    [SerializeField]
    private float detectionDistance = 0.75f;

    [SerializeField]
    private float sensorRadius = 0.3f;

    [SerializeField]
    private float sensorHeight = 0.5f;

    [SerializeField]
    private LayerMask blockingMask;

    #endregion

    #region Vision Settings

    [Header("Vision")]
    [SerializeField]
    private float visionRadius = 8f;

    [SerializeField]
    private float eyeHeight = 1f;

    [SerializeField]
    private float fieldOfView = 90f;

    [SerializeField]
    private LayerMask playerMask;

    [SerializeField]
    private LayerMask visionBlockMask;

    #endregion

    #region Private Variables

    private AgentContext context;

    #endregion

    #region Unity Methods

    /// <summary>
    /// Gets the shared Day 22 agent context.
    /// </summary>
    private void Awake()
    {
        context = GetComponent<AgentContext>();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Refreshes locally available directions before the agent makes a movement decision.
    /// </summary>
    public void RefreshAvailableDirections()
    {
        context.ClearAvailableDirections();
        AddDirectionIfAvailable(transform.forward);
        AddDirectionIfAvailable(transform.right);
        AddDirectionIfAvailable(-transform.forward);
        AddDirectionIfAvailable(-transform.right);

        DetectPlayer();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Adds a local direction when the SphereCast reports it as clear.
    /// </summary>
    private void AddDirectionIfAvailable(Vector3 direction)
    {
        if (!IsDirectionAvailable(direction))
        {
            return;
        }

        context.AddAvailableDirection(direction);
    }

    /// <summary>
    /// Checks a local direction for permanent or contextual obstacles.
    /// </summary>
    private bool IsDirectionAvailable(Vector3 direction)
    {
        Vector3 origin = transform.position + Vector3.up * sensorHeight;
        return !Physics.SphereCast(origin, sensorRadius, direction.normalized, out RaycastHit hit, detectionDistance, blockingMask, QueryTriggerInteraction.Collide);
    }

    private void DetectPlayer()
    {
        context.VisiblePlayer = null;

        Collider[] colliders =
            Physics.OverlapSphere(
                transform.position,
                visionRadius,
                playerMask);

        foreach (Collider collider in colliders)
        {
            Transform player = collider.transform.root;

            if (!IsInsideFieldOfView(player))
            {
                continue;
            }

            if (!HasLineOfSight(player))
            {
                continue;
            }

            context.VisiblePlayer = player;
            return;
        }
    }

    private bool HasLineOfSight(Transform target)
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;

        Vector3 targetPosition = target.position + Vector3.up * eyeHeight;

        Vector3 direction = targetPosition - origin;

        float distance = direction.magnitude;

        return !Physics.Raycast(
            origin,
            direction.normalized,
            distance,
            visionBlockMask);
    }

    private bool IsInsideFieldOfView(
    Transform player)
    {
        Vector3 directionToPlayer =
            player.position - transform.position;

        float angle =
            Vector3.Angle(
                transform.forward,
                directionToPlayer);

        return angle <= fieldOfView * 0.5f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            visionRadius);

        Vector3 leftBoundary =
            Quaternion.Euler(
                0,
                -fieldOfView * 0.5f,
                0)
            * transform.forward;

        Vector3 rightBoundary =
            Quaternion.Euler(
                0,
                fieldOfView * 0.5f,
                0)
            * transform.forward;

        Gizmos.color = Color.cyan;

        Gizmos.DrawRay(
            transform.position,
            leftBoundary * visionRadius);

        Gizmos.DrawRay(
            transform.position,
            rightBoundary * visionRadius);
    }

    #endregion
}
