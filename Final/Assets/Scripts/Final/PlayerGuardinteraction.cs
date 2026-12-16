using UnityEngine;

public class PlayerGuardInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [SerializeField] private float interactionRange = 1.5f;

    [SerializeField] private LayerMask guardLayer;

    [Header("Incapacitation")]
    [SerializeField]
    [Range(0f, 180f)]
    private float behindAngle = 60f;

    private void Update()
    {
        if (Input.GetKeyDown(interactionKey))
        {
            AttemptIncapacitation();
        }
    }

    private void AttemptIncapacitation()
    {
        Collider[] nearbyColliders =
            Physics.OverlapSphere(
                transform.position,
                interactionRange,
                guardLayer
            );

        PatrolGuardContext closestGuard = null;

        float closestDistance = float.MaxValue;

        foreach (Collider collider in nearbyColliders)
        {
            PatrolGuardContext guard =
                collider.GetComponentInParent<PatrolGuardContext>();

            if (guard == null)
            {
                continue;
            }

            if (guard.IsIncapacitated)
            {
                continue;
            }

            if (!IsBehindGuard(guard.transform))
            {
                continue;
            }

            float distance =
                Vector3.Distance(
                    transform.position,
                    guard.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestGuard = guard;
            }
        }

        if (closestGuard != null)
        {
            closestGuard.Incapacitate();
        }
    }

    private bool IsBehindGuard(Transform guard)
    {
        Vector3 directionToPlayer =
            transform.position - guard.position;

        directionToPlayer.y = 0f;

        if (directionToPlayer.sqrMagnitude <= 0.0001f)
        {
            return false;
        }

        Vector3 guardForward = guard.forward;

        guardForward.y = 0f;

        if (guardForward.sqrMagnitude <= 0.0001f)
        {
            return false;
        }

        Vector3 guardBackward = -guardForward.normalized;

        float angle =
            Vector3.Angle(
                guardBackward,
                directionToPlayer
            );

        return angle <= behindAngle;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}