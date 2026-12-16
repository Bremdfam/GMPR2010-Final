using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AgentContext))]
[RequireComponent(typeof(ContextSensor))]
public class PathFollower : MonoBehaviour
{
    [Header("Pathfinding")]
    [SerializeField] private PathGrid pathGrid;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float nodeReachDistance = 0.2f;

    [Header("Repathing")]
    [SerializeField] private float repathInterval = 0.5f;

    private Rigidbody rigidBody;
    private AgentContext context;
    private ContextSensor contextSensor;

    private Transform currentTarget;
    private float repathTimer;

    public bool HasDestination
    {
        get { return currentTarget != null; }
    }

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        context = GetComponent<AgentContext>();
        contextSensor = GetComponent<ContextSensor>();

        rigidBody.useGravity = false;
        rigidBody.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void FixedUpdate()
    {
        if (currentTarget == null)
        {
            return;
        }

        contextSensor.RefreshAvailableDirections();

        repathTimer += Time.fixedDeltaTime;

        if (repathTimer >= repathInterval)
        {
            repathTimer = 0f;

            RequestPath(currentTarget.position);
        }

        FollowPath();
    }

    public void SetDestination(
        Transform destination)
    {
        currentTarget = destination;

        RequestPath(destination.position);
    }

    public void SetDestination(
        Vector3 destination)
    {
        RequestPath(destination);
    }

    public void ClearDestination()
    {
        currentTarget = null;

        context.CurrentPath.Clear();
        context.ClearCommittedDirection();
    }

    private void RequestPath(
        Vector3 destination)
    {
        pathGrid.RefreshWalkability();

        GridNode startNode = pathGrid.WorldToNode(transform.position);

        GridNode goalNode = pathGrid.WorldToNode(destination);

        if (startNode == null || goalNode == null)
        {
            return;
        }

        List<GridNode> newPath = pathGrid.RunSearch(startNode, goalNode);

        context.SetPath(newPath, goalNode);
    }

    private void FollowPath()
    {
        if (context.CurrentPath.Count == 0)
        {
            return;
        }

        if (context.CurrentPathIndex >=
            context.CurrentPath.Count)
        {
            return;
        }

        GridNode currentNode = context.CurrentPath[context.CurrentPathIndex];

        Vector3 directionToNode = currentNode.WorldPosition - rigidBody.position;

        directionToNode.y = 0f;

        if (directionToNode.magnitude <= nodeReachDistance)
        {
            context.CurrentPathIndex++;

            if (context.CurrentPathIndex >= context.CurrentPath.Count)
            {
                return;
            }

            currentNode = context.CurrentPath[context.CurrentPathIndex];

            directionToNode = currentNode.WorldPosition - rigidBody.position;

            directionToNode.y = 0f;
        }

        Vector3 moveDirection = SelectBestAvailableDirection(directionToNode);

        if (moveDirection.sqrMagnitude <= 0f)
        {
            return;
        }

        RotateAgent(moveDirection);
        MoveAgent(moveDirection);
    }

    private Vector3 SelectBestAvailableDirection(Vector3 desiredDirection)
    {
        if (context.AvailableDirections.Count == 0)
        {
            context.ClearCommittedDirection();
            return Vector3.zero;
        }

        Vector3 bestDirection = Vector3.zero;

        float bestAlignment = float.NegativeInfinity;

        Vector3 normalizedDesired = desiredDirection.normalized;

        foreach (Vector3 direction in context.AvailableDirections)
        {
            float alignment =
                Vector3.Dot(
                    direction,
                    normalizedDesired);

            if (alignment > bestAlignment)
            {
                bestAlignment = alignment;
                bestDirection = direction;
            }
        }

        context.SetCommittedDirection(bestDirection);

        return bestDirection;
    }

    private void RotateAgent(Vector3 movementDirection)
    {
        Quaternion targetRotation = Quaternion.LookRotation(movementDirection);

        Quaternion nextRotation =
            Quaternion.Slerp(
                rigidBody.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime);

        rigidBody.MoveRotation(nextRotation);
    }

    private void MoveAgent(Vector3 movementDirection)
    {
        Vector3 nextPosition =
            rigidBody.position
            + movementDirection
            * moveSpeed
            * Time.fixedDeltaTime;

        rigidBody.MovePosition(nextPosition);
    }
}