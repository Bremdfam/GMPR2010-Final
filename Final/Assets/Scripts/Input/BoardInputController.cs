using UnityEngine;
using UnityEngine.InputSystem;

/*
 * PROVIDED FILE
 *
 * Uses Unity's Input System package for pointer selection and board commands.
 */
public class BoardInputController : MonoBehaviour
{
    [SerializeField]
    private Camera boardCamera;
    [SerializeField]
    private LayerMask hexCellLayerMask;
    [SerializeField]
    private TileModificationController modificationController;

    [Header("Input Actions")]
    [SerializeField]
    private InputActionReference pointAction;
    [SerializeField]
    private InputActionReference selectAction;
    [SerializeField]
    private InputActionReference rotateFirstClockwiseAction;
    [SerializeField]
    private InputActionReference rotateFirstCounterClockwiseAction;
    [SerializeField]
    private InputActionReference rotateSecondClockwiseAction;
    [SerializeField]
    private InputActionReference rotateSecondCounterClockwiseAction;
    [SerializeField]
    private InputActionReference confirmAction;
    [SerializeField]
    private InputActionReference cancelAction;
    [SerializeField]
    private InputActionReference passAction;

    private void OnEnable()
    {
        EnableAll();

        selectAction.action.performed += OnSelect;
        rotateFirstClockwiseAction.action.performed += OnRotateFirstClockwise;
        rotateFirstCounterClockwiseAction.action.performed += OnRotateFirstCounterClockwise;
        rotateSecondClockwiseAction.action.performed += OnRotateSecondClockwise;
        rotateSecondCounterClockwiseAction.action.performed += OnRotateSecondCounterClockwise;
        confirmAction.action.performed += OnConfirm;
        cancelAction.action.performed += OnCancel;
        passAction.action.performed += OnPass;
    }

    private void OnDisable()
    {
        selectAction.action.performed -= OnSelect;
        rotateFirstClockwiseAction.action.performed -= OnRotateFirstClockwise;
        rotateFirstCounterClockwiseAction.action.performed -= OnRotateFirstCounterClockwise;
        rotateSecondClockwiseAction.action.performed -= OnRotateSecondClockwise;
        rotateSecondCounterClockwiseAction.action.performed -= OnRotateSecondCounterClockwise;
        confirmAction.action.performed -= OnConfirm;
        cancelAction.action.performed -= OnCancel;
        passAction.action.performed -= OnPass;

        DisableAll();
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        Vector2 pointerPosition = pointAction.action.ReadValue<Vector2>();
        Ray ray = boardCamera.ScreenPointToRay(pointerPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 500f, hexCellLayerMask))
        {
            HexCell cell = hit.collider.GetComponentInParent<HexCell>();

            modificationController.SelectCell(cell);
        }
    }

    private void OnRotateFirstClockwise(InputAction.CallbackContext context)
    {
        modificationController.RotateFirstClockwise();
    }
    private void OnRotateFirstCounterClockwise(InputAction.CallbackContext context)
    {
        modificationController.RotateFirstCounterClockwise();
    }
    private void OnRotateSecondClockwise(InputAction.CallbackContext context)
    {
        modificationController.RotateSecondClockwise();
    }
    private void OnRotateSecondCounterClockwise(InputAction.CallbackContext context)
    {
        modificationController.RotateSecondCounterClockwise();
    }
    private void OnConfirm(InputAction.CallbackContext context)
    {
        modificationController.ConfirmPreview();
    }
    private void OnCancel(InputAction.CallbackContext context)
    {
        modificationController.CancelPreview();
    }
    private void OnPass(InputAction.CallbackContext context)
    {
        modificationController.PassTurn();
    }

    private void EnableAll()
    {
        pointAction.action.Enable();
        selectAction.action.Enable();
        rotateFirstClockwiseAction.action.Enable();
        rotateFirstCounterClockwiseAction.action.Enable();
        rotateSecondClockwiseAction.action.Enable();
        rotateSecondCounterClockwiseAction.action.Enable();
        confirmAction.action.Enable();
        cancelAction.action.Enable();
        passAction.action.Enable();
    }

    private void DisableAll()
    {
        pointAction.action.Disable();
        selectAction.action.Disable();
        rotateFirstClockwiseAction.action.Disable();
        rotateFirstCounterClockwiseAction.action.Disable();
        rotateSecondClockwiseAction.action.Disable();
        rotateSecondCounterClockwiseAction.action.Disable();
        confirmAction.action.Disable();
        cancelAction.action.Disable();
        passAction.action.Disable();
    }
}
