using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Base class for all Orc AI controllers.
    /// </summary>
    [RequireComponent(typeof(OrcAgentContext))]
    [RequireComponent(typeof(OrcMovementController))]
    public abstract class OrcController : MonoBehaviour
    {
        #region Protected Variables

        protected OrcAgentContext Context;
        protected OrcMovementController MovementController;

        #endregion

        #region Unity Methods

        /// <summary>
        /// Caches required component references.
        /// </summary>
        protected virtual void Awake()
        {
            Context = GetComponent<OrcAgentContext>();
            MovementController = GetComponent<OrcMovementController>();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Evaluates the current context and chooses a movement direction.
        /// </summary>
        public abstract CardinalDirection ChooseDirection();

        /// <summary>
        /// Determines whether this Orc is currently allowed to reverse direction.
        /// </summary>
        public virtual bool AllowReverse()
        {
            return false;
        }

        #endregion

        #region Protected Helper Methods

        /// <summary>
        /// Returns an available direction toward the supplied target position.
        /// </summary>
        protected CardinalDirection MoveToward(Vector3 targetPosition)
        {
            return MovementController.GetDirectionToward(targetPosition);
        }

        /// <summary>
        /// Returns an available direction away from the supplied target position.
        /// </summary>
        protected CardinalDirection MoveAway(Vector3 targetPosition)
        {
            return MovementController.GetDirectionAwayFrom(targetPosition);
        }

        /// <summary>
        /// Returns a random available movement direction.
        /// </summary>
        protected CardinalDirection GetRandomDirection()
        {
            return MovementController.GetRandomDirection();
        }

        /// <summary>
        /// Returns a random available movement direction for wandering.
        /// </summary>
        protected CardinalDirection Wander()
        {
            return GetRandomDirection();
        }

        /// <summary>
        /// Determines whether a direction is currently available.
        /// </summary>
        protected bool IsDirectionAvailable(CardinalDirection direction)
        {
            return Context.AvailableDirections.Contains(direction);
        }

        #endregion
    }
}
