using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Builds the Orc's current perception context from nearby objects and movement hazards.
    /// </summary>
    [RequireComponent(typeof(OrcAgentContext))]
    public sealed class OrcPerceptionSensor : MonoBehaviour
    {
        #region Inspector Variables

        [SerializeField]
        private float perceptionRadius = 7f;

        [SerializeField]
        private float eyeHeight = 0.45f;

        [SerializeField]
        private float movementDetectionDistance = 0.62f;

        [SerializeField]
        private float movementSensorRadius = 0.28f;

        [SerializeField]
        private float movementSensorHeight = 0.25f;

        [SerializeField]
        private LayerMask detectedObjectMask;

        [SerializeField]
        private LayerMask visionObstructionMask;

        [SerializeField]
        private LayerMask movementBlockMask;

        #endregion

        #region Private Variables

        private OrcAgentContext context;

        #endregion

        #region Unity Methods

        /// <summary>
        /// Caches the Orc context component.
        /// </summary>
        private void Awake()
        {
            context = GetComponent<OrcAgentContext>();
        }

        /// <summary>
        /// Rebuilds the Orc's current context each frame.
        /// </summary>
        private void Update()
        {
            BuildContext();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Clears old values and rebuilds object and movement perception.
        /// </summary>
        private void BuildContext()
        {
            context.ClearPerception();
            context.AvailableDirections.Clear();

            DetectVisibleObjects();

            AddAvailableDirection(CardinalDirection.North);
            AddAvailableDirection(CardinalDirection.East);
            AddAvailableDirection(CardinalDirection.South);
            AddAvailableDirection(CardinalDirection.West);
        }

        /// <summary>
        /// Adds a cardinal direction when walls and pits do not block movement.
        /// </summary>
        private void AddAvailableDirection(CardinalDirection direction)
        {
            if (IsDirectionAvailable(direction.ToVector()))
            {
                context.AvailableDirections.Add(direction);
            }
        }

        /// <summary>
        /// Detects visible players, swords, and the chest.
        /// </summary>
        private void DetectVisibleObjects()
        {
            // Required:
            // - Physics.OverlapSphere
            // - detectedObjectMask
            // - Physics.Raycast
            // - visionObstructionMask
            // - Player, Sword, and Chest tags
            //
            // Populate:
            // - context.VisiblePlayer
            // - context.VisibleSword
            // - context.VisibleChest

            Collider[] detectedColliders = Physics.OverlapSphere(
                transform.position,
                perceptionRadius,
                detectedObjectMask,
                QueryTriggerInteraction.Collide);

            foreach (Collider detectedCollider in detectedColliders)
            {
                Transform detectedObject = GetDetectedObject(detectedCollider);

                if (detectedObject == null)
                {
                    continue;
                }

                if (!HasLineOfSight(detectedObject))
                {
                    continue;
                }

                if (detectedObject.CompareTag("Player"))
                {
                    context.VisiblePlayer = detectedObject;
                    continue;
                }

                if (detectedObject.CompareTag("Sword"))
                {
                    context.VisibleSword = detectedObject;
                    continue;
                }

                if (detectedObject.CompareTag("Chest"))
                {
                    context.VisibleChest = detectedObject;
                }
            }
        }

        /// <summary>
        /// Finds a detectable tagged object in a collider's transform hierarchy.
        /// </summary>
        private Transform GetDetectedObject(Collider detectedCollider)
        {
            // Search for the Player, Sword, or Chest tag.
            Transform currentTransform = detectedCollider.transform;

            while (currentTransform != null)
            {
                if (currentTransform.CompareTag("Player")
                    || currentTransform.CompareTag("Sword")
                    || currentTransform.CompareTag("Chest"))
                {
                    return currentTransform;
                }

                currentTransform = currentTransform.parent;
            }

            return null;
        }

        /// <summary>
        /// Determines whether walls block sight to a detected object.
        /// </summary>
        private bool HasLineOfSight(Transform detectedObject)
        {
            // Required:
            // - Physics.Raycast
            // - visionObstructionMask
            //
            // Walls block sight.
            // Pits do not block sight.

            Vector3 rayOrigin = transform.position + Vector3.up * eyeHeight;
            Vector3 detectedObjectPosition = detectedObject.position + Vector3.up * eyeHeight;
            Vector3 directionTodetectedObject = detectedObjectPosition - rayOrigin;
            float distanceTodetectedObject = directionTodetectedObject.magnitude;

            return !Physics.Raycast(
                rayOrigin,
                directionTodetectedObject.normalized,
                distanceTodetectedObject,
                visionObstructionMask,
                QueryTriggerInteraction.Ignore);
        }

        /// <summary>
        /// Determines whether walls or pits block movement in a direction.
        /// </summary>
        private bool IsDirectionAvailable(Vector3 direction)
        {
            // Required:
            // - Physics.SphereCast
            // - movementBlockMask
            //
            // Return true only when movement is available.
            Vector3 origin = transform.position + Vector3.up * movementSensorHeight;

            bool hasHit = Physics.SphereCast(
                origin,
                movementSensorRadius,
                direction.normalized,
                out RaycastHit hit,
                movementDetectionDistance,
                movementBlockMask,
                QueryTriggerInteraction.Collide);

            if (!hasHit)
            {
                return true;
            }

            return false;
        }

        #endregion
    }
}
