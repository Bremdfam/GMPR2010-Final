using System;
using System.Collections.Generic;
using UnityEngine;

/*
 * PROVIDED FILE
 *
 * Represents one movable road piece.
 *
 * Base Road Exits describe the road when local Y rotation is zero.
 * Current road orientation is calculated from the Transform.
 *
 * Expected hierarchy:
 *
 * RoadTile
 * └── Road_Prefab
 *     ├── Terrain Mesh
 *     └── Road Mesh
 */
public class RoadTile : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField]
    private List<HexDirection> baseRoadExits = new List<HexDirection>();

    [SerializeField]
    private int movementCost = 1;

    [SerializeField]
    private float rotationWarningTolerance = 1f;

    #endregion

    #region Private Variables

    // Current orientation represented as a clockwise step from 0 through 5.
    private int rotationSteps;

    // Renderer belonging only to the road portion of the visual tile.
    private Renderer roadRenderer;

    // Applies a colour to this renderer without creating a new material instance.
    private MaterialPropertyBlock colourPropertyBlock;

    // Colour property supported by the road material's shader.
    private int colourPropertyId;

    private bool isInitialized;

    #endregion

    #region Public Properties

    public int MovementCost
    {
        get { return movementCost; }
    }

    public int RotationSteps
    {
        get { return rotationSteps; }
    }

    #endregion

    #region Unity Methods

    /// <summary>
    /// Initializes the road data if the HexCell has not already done so.
    /// </summary>
    private void Awake()
    {
        Initialize();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Caches the road orientation and road renderer.
    /// </summary>
    public void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        SynchronizeRotationFromTransform();
        FindRoadRenderer();

        colourPropertyBlock = new MaterialPropertyBlock();
        isInitialized = true;
    }

    /// <summary>
    /// Returns whether this road currently contains an exit in the supplied direction.
    /// </summary>
    public bool HasRoadExit(HexDirection worldDirection)
    {
        foreach (HexDirection baseDirection in baseRoadExits)
        {
            HexDirection rotatedDirection = HexDirectionUtility.Rotate(baseDirection, rotationSteps);

            if (rotatedDirection == worldDirection)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Rotates the road clockwise by one hex side.
    /// </summary>
    public void RotateClockwise()
    {
        SetRotation(rotationSteps + 1);
    }

    /// <summary>
    /// Rotates the road counter-clockwise by one hex side.
    /// </summary>
    public void RotateCounterClockwise()
    {
        SetRotation(rotationSteps - 1);
    }

    /// <summary>
    /// Sets the road orientation using a number of 60-degree rotation steps.
    /// </summary>
    public void SetRotation(int newRotationSteps)
    {
        rotationSteps = HexDirectionUtility.NormalizeSteps(newRotationSteps);
        transform.localRotation = Quaternion.Euler(0f, rotationSteps * 60f, 0f);
    }

    /// <summary>
    /// Moves the RoadTile beneath a new HexCell while preserving its rotation.
    /// </summary>
    public void SetCellParent(Transform cellTransform)
    {
        int preservedRotationSteps = rotationSteps;

        transform.SetParent(cellTransform, false);
        transform.localPosition = Vector3.zero;

        SetRotation(preservedRotationSteps);
    }

    /// <summary>
    /// Applies a temporary path colour to the road mesh.
    /// </summary>
    public void SetPathColour(Color colour)
    {
        if (roadRenderer == null)
        {
            return;
        }

        roadRenderer.GetPropertyBlock(colourPropertyBlock);
        colourPropertyBlock.SetColor(colourPropertyId, colour);
        roadRenderer.SetPropertyBlock(colourPropertyBlock);
    }

    /// <summary>
    /// Removes the path-colour override.
    /// </summary>
    public void RestorePathColour()
    {
        if (roadRenderer != null)
        {
            roadRenderer.SetPropertyBlock(null);
        }
    }

    /// <summary>
    /// Captures the state required to restore this road after a rejected modification.
    /// </summary>
    public RoadTileState CaptureState()
    {
        return new RoadTileState(this, rotationSteps);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Converts the authored Transform rotation into a normalized 0 through 5 orientation.
    /// </summary>
    private void SynchronizeRotationFromTransform()
    {
        float authoredRotation = transform.localEulerAngles.y;
        int calculatedSteps = Mathf.RoundToInt(authoredRotation / 60f);
        float nearestValidAngle = calculatedSteps * 60f;

        float angleDifference = Mathf.Abs(Mathf.DeltaAngle(authoredRotation, nearestValidAngle));

        if (angleDifference > rotationWarningTolerance)
        {
            Debug.LogWarning($"RoadTile {name} has a Y rotation of {authoredRotation:F2} degrees. Road tiles should use 60-degree increments. " +
                $"The nearest valid orientation will be used.",
                this);
        }

        rotationSteps = HexDirectionUtility.NormalizeSteps(calculatedSteps);
        transform.localRotation = Quaternion.Euler(0f, rotationSteps * 60f, 0f);
    }

    /// <summary>
    /// Finds the renderer on the second child of the visual prefab.
    /// </summary>
    private void FindRoadRenderer()
    {
        if (transform.childCount == 0)
        {
            Debug.LogError($"RoadTile \"{name}\" has no visual prefab child.", this);

            return;
        }

        Transform roadPrefab = transform.GetChild(0);

        if (roadPrefab.childCount < 2)
        {
            Debug.LogError($"RoadTile {name} requires the road mesh to be the second child of its visual prefab.", this);

            return;
        }

        Transform roadMesh = roadPrefab.GetChild(1);
        roadRenderer = roadMesh.GetComponent<Renderer>();

        if (roadRenderer == null)
        {
            Debug.LogError($"RoadTile {name} could not find a Renderer on the second child of its visual prefab.", roadMesh);

            return;
        }

        SelectColourProperty();
    }

    /// <summary>
    /// Finds the colour property supported by the road material.
    /// </summary>
    private void SelectColourProperty()
    {
        Material roadMaterial = roadRenderer.sharedMaterial;

        if (roadMaterial == null)
        {
            Debug.LogError($"RoadTile {name} has no road material.", roadRenderer);

            return;
        }

        int baseColourProperty = Shader.PropertyToID("_BaseColor");
        int standardColourProperty = Shader.PropertyToID("_Color");

        if (roadMaterial.HasProperty(baseColourProperty))
        {
            colourPropertyId = baseColourProperty;
        }
        else if (roadMaterial.HasProperty(standardColourProperty))
        {
            colourPropertyId = standardColourProperty;
        }
        else
        {
            Debug.LogError($"Road material {roadMaterial.name} does not support _BaseColor or _Color.", roadRenderer);
        }
    }

    #endregion
}

[Serializable]
public struct RoadTileState
{
    public RoadTile Tile;
    public int RotationSteps;

    public RoadTileState(RoadTile tile, int rotationSteps)
    {
        Tile = tile;
        RotationSteps = rotationSteps;
    }
}