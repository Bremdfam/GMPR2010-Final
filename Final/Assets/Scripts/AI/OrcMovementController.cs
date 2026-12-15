using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Executes grid-aligned Orc movement and enforces direction commitment.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(OrcAgentContext))]
    public sealed class OrcMovementController : MonoBehaviour
    {
        #region Inspector Variables

        [SerializeField]
        private float movementSpeed = 2.5f;

        [SerializeField]
        private float turnSpeed = 720f;

        [SerializeField]
        private float cellSize = 1f;

        [SerializeField]
        private float cellCenterThreshold = 0.09f;

        [SerializeField]
        private float corridorAlignmentStrength = 0.12f;

        [SerializeField]
        private float swordBoostMultiplier = 1.35f;

        [SerializeField]
        private float swordBoostDuration = 5f;

        #endregion

        #region Private Variables

        private Rigidbody rigidBody;
        private OrcAgentContext context;
        private OrcController controller;

        private CardinalDirection currentDirection =
            CardinalDirection.None;

        private Vector3 lastDecisionCenter;
        private Vector3 spawnPosition;

        private bool isBoosted;
        private Coroutine boostRoutine;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the Orc's current committed movement direction.
        /// </summary>
        public CardinalDirection CurrentDirection
        {
            get
            {
                return currentDirection;
            }
        }

        #endregion

        #region Unity Methods

        /// <summary>
        /// Caches required components, stores the spawn position,
        /// and configures the Rigidbody.
        /// </summary>
        private void Awake()
        {
            rigidBody = GetComponent<Rigidbody>();
            context = GetComponent<OrcAgentContext>();
            controller = GetComponent<OrcController>();

            spawnPosition = transform.position;

            lastDecisionCenter = new Vector3(
                float.PositiveInfinity,
                rigidBody.position.y,
                float.PositiveInfinity);

            rigidBody.useGravity = false;

            rigidBody.constraints =
                RigidbodyConstraints.FreezeRotationX
                | RigidbodyConstraints.FreezeRotationZ
                | RigidbodyConstraints.FreezePositionY;
        }

        /// <summary>
        /// Updates the committed direction and moves the Orc.
        /// </summary>
        private void FixedUpdate()
        {
            if (context.AvailableDirections.Count == 0)
            {
                currentDirection = CardinalDirection.None;
                return;
            }

            Vector3 cellCenter = GetNearestCellCenter(rigidBody.position);
            bool nearCellCenter = IsNearCellCenter(cellCenter);
            bool enteredNewCenter = HasEnteredNewCenter(
                cellCenter,
                nearCellCenter);

            bool directionBlocked =
                currentDirection != CardinalDirection.None
                && !context.AvailableDirections.Contains(currentDirection);

            bool needsInitialDirection =
                currentDirection == CardinalDirection.None;

            if (needsInitialDirection
                || directionBlocked
                || enteredNewCenter)
            {
                if (nearCellCenter)
                {
                    SnapToCellCenter(cellCenter);
                    lastDecisionCenter = cellCenter;
                }

                UpdateDirection();
            }

            AlignToCorridor();
            Move();
            Rotate();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Returns the best available direction toward a target position.
        /// </summary>
        public CardinalDirection GetDirectionToward(
            Vector3 targetPosition)
        {
            Vector3 directionToTarget =
                targetPosition - transform.position;

            directionToTarget.y = 0f;

            return GetBestDirection(directionToTarget);
        }

        /// <summary>
        /// Returns the best available direction away from a target position.
        /// </summary>
        public CardinalDirection GetDirectionAwayFrom(
            Vector3 targetPosition)
        {
            Vector3 directionAwayFromTarget =
                transform.position - targetPosition;

            directionAwayFromTarget.y = 0f;

            return GetBestDirection(directionAwayFromTarget);
        }

        /// <summary>
        /// Returns a random available direction while respecting
        /// reverse restrictions.
        /// </summary>
        public CardinalDirection GetRandomDirection()
        {
            List<CardinalDirection> validDirections =
                GetValidDirections();

            if (validDirections.Count == 0)
            {
                return CardinalDirection.None;
            }

            int randomIndex = Random.Range(0, validDirections.Count);

            return validDirections[randomIndex];
        }

        /// <summary>
        /// Activates or refreshes the temporary sword speed boost.
        /// </summary>
        public void ActivateSwordBoost()
        {
            if (boostRoutine != null)
            {
                StopCoroutine(boostRoutine);
            }

            boostRoutine = StartCoroutine(SwordBoostTimer());
        }

        /// <summary>
        /// Returns the Orc to its original spawn position.
        /// </summary>
        public void Respawn()
        {
            if (boostRoutine != null)
            {
                StopCoroutine(boostRoutine);
            }

            boostRoutine = null;
            isBoosted = false;

            Teleport(spawnPosition);
        }

        /// <summary>
        /// Immediately moves the Orc to a world-space position
        /// and resets its committed movement.
        /// </summary>
        public void Teleport(Vector3 position)
        {
            rigidBody.position = position;
            transform.position = position;

            currentDirection = CardinalDirection.None;

            lastDecisionCenter = new Vector3(
                float.PositiveInfinity,
                position.y,
                float.PositiveInfinity);
        }

        #endregion

        #region Private Movement Methods

        /// <summary>
        /// Chooses a new committed direction from the Orc controller.
        /// </summary>
        private void UpdateDirection()
        {
            if (context.AvailableDirections.Count == 1)
            {
                currentDirection = context.AvailableDirections[0];
                return;
            }

            CardinalDirection desiredDirection =
                controller.ChooseDirection();

            if (CanUseDirection(desiredDirection))
            {
                currentDirection = desiredDirection;
                return;
            }

            if (CanContinueCurrentDirection())
            {
                return;
            }

            currentDirection = GetRandomDirection();
        }

        /// <summary>
        /// Moves the Rigidbody in the committed direction.
        /// </summary>
        private void Move()
        {
            if (currentDirection == CardinalDirection.None)
            {
                return;
            }

            if (!context.AvailableDirections.Contains(currentDirection))
            {
                return;
            }

            float currentSpeed = movementSpeed;

            if (isBoosted)
            {
                currentSpeed *= swordBoostMultiplier;
            }

            Vector3 movement =
                currentDirection.ToVector()
                * currentSpeed
                * Time.fixedDeltaTime;

            rigidBody.MovePosition(rigidBody.position + movement);
        }

        /// <summary>
        /// Rotates the Orc to face its committed direction.
        /// </summary>
        private void Rotate()
        {
            if (currentDirection == CardinalDirection.None)
            {
                return;
            }

            Vector3 movementDirection = currentDirection.ToVector();

            Quaternion targetRotation = Quaternion.LookRotation(
                movementDirection,
                Vector3.up);

            Quaternion newRotation = Quaternion.RotateTowards(
                rigidBody.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime);

            rigidBody.MoveRotation(newRotation);
        }

        /// <summary>
        /// Gradually aligns the Orc with the center of its current corridor.
        /// </summary>
        private void AlignToCorridor()
        {
            if (currentDirection == CardinalDirection.None)
            {
                return;
            }

            Vector3 position = rigidBody.position;

            if (currentDirection == CardinalDirection.North
                || currentDirection == CardinalDirection.South)
            {
                float alignedX =
                    Mathf.Round(position.x / cellSize) * cellSize;

                position.x = Mathf.Lerp(
                    position.x,
                    alignedX,
                    corridorAlignmentStrength);
            }
            else
            {
                float alignedZ =
                    Mathf.Round(position.z / cellSize) * cellSize;

                position.z = Mathf.Lerp(
                    position.z,
                    alignedZ,
                    corridorAlignmentStrength);
            }

            rigidBody.position = position;
        }

        /// <summary>
        /// Snaps the Orc to the center of the supplied grid cell.
        /// </summary>
        private void SnapToCellCenter(Vector3 cellCenter)
        {
            Vector3 position = rigidBody.position;

            position.x = cellCenter.x;
            position.z = cellCenter.z;

            rigidBody.position = position;
            transform.position = position;
        }

        #endregion

        #region Private Direction Methods

        /// <summary>
        /// Determines whether the requested direction is available
        /// and permitted.
        /// </summary>
        private bool CanUseDirection(
            CardinalDirection direction)
        {
            if (direction == CardinalDirection.None)
            {
                return false;
            }

            if (!context.AvailableDirections.Contains(direction))
            {
                return false;
            }

            if (currentDirection == CardinalDirection.None)
            {
                return true;
            }

            if (direction != currentDirection.Opposite())
            {
                return true;
            }

            if (IsDeadEnd())
            {
                return true;
            }

            return controller.AllowReverse();
        }

        /// <summary>
        /// Determines whether the current committed direction
        /// remains available.
        /// </summary>
        private bool CanContinueCurrentDirection()
        {
            return currentDirection
                       != CardinalDirection.None
                && context.AvailableDirections.Contains(
                    currentDirection);
        }

        /// <summary>
        /// Determines whether the Orc has only one available direction.
        /// </summary>
        private bool IsDeadEnd()
        {
            return context.AvailableDirections.Count == 1;
        }

        /// <summary>
        /// Returns the available direction most closely aligned
        /// with a desired vector.
        /// </summary>
        private CardinalDirection GetBestDirection(
            Vector3 desiredVector)
        {
            List<CardinalDirection> validDirections =
                GetValidDirections();

            if (validDirections.Count == 0)
            {
                return CardinalDirection.None;
            }

            if (desiredVector.sqrMagnitude < 0.001f)
            {
                return validDirections[0];
            }

            desiredVector.Normalize();

            CardinalDirection bestDirection =
                validDirections[0];

            float bestAlignment = Vector3.Dot(
                bestDirection.ToVector(),
                desiredVector);

            for (int index = 1;
                index < validDirections.Count;
                index++)
            {
                CardinalDirection direction =
                    validDirections[index];

                float alignment = Vector3.Dot(
                    direction.ToVector(),
                    desiredVector);

                if (alignment > bestAlignment)
                {
                    bestAlignment = alignment;
                    bestDirection = direction;
                }
            }

            return bestDirection;
        }

        /// <summary>
        /// Creates a list of available directions that respect
        /// reverse restrictions.
        /// </summary>
        private List<CardinalDirection> GetValidDirections()
        {
            List<CardinalDirection> validDirections =
                new();

            foreach (
                CardinalDirection direction
                in context.AvailableDirections)
            {
                if (CanUseDirection(direction))
                {
                    validDirections.Add(direction);
                }
            }

            if (validDirections.Count == 0 && IsDeadEnd())
            {
                validDirections.Add(
                    context.AvailableDirections[0]);
            }

            return validDirections;
        }

        #endregion

        #region Private Grid Methods

        /// <summary>
        /// Determines whether the Orc is close enough to a cell center
        /// to make a new movement decision.
        /// </summary>
        private bool IsNearCellCenter(Vector3 cellCenter)
        {
            Vector3 offset = rigidBody.position - cellCenter;
            offset.y = 0f;

            return offset.sqrMagnitude
                <= cellCenterThreshold * cellCenterThreshold;
        }

        /// <summary>
        /// Determines whether the Orc has entered a cell center that
        /// has not already been used as a decision point.
        /// </summary>
        private bool HasEnteredNewCenter(
            Vector3 cellCenter,
            bool nearCellCenter)
        {
            if (!nearCellCenter)
            {
                return false;
            }

            Vector3 centerDifference =
                cellCenter - lastDecisionCenter;

            centerDifference.y = 0f;

            float minimumCenterDistance = cellSize * 0.2f;

            return centerDifference.sqrMagnitude
                > minimumCenterDistance * minimumCenterDistance;
        }

        /// <summary>
        /// Calculates the nearest grid-cell center for a world-space
        /// position.
        /// </summary>
        private Vector3 GetNearestCellCenter(Vector3 position)
        {
            float xPosition =
                Mathf.Round(position.x / cellSize) * cellSize;

            float zPosition =
                Mathf.Round(position.z / cellSize) * cellSize;

            return new Vector3(
                xPosition,
                rigidBody.position.y,
                zPosition);
        }

        /// <summary>
        /// Manages the duration of the Orc's sword speed boost.
        /// </summary>
        private IEnumerator SwordBoostTimer()
        {
            isBoosted = true;

            yield return new WaitForSeconds(
                swordBoostDuration);

            isBoosted = false;
            boostRoutine = null;
        }

        #endregion
    }
}