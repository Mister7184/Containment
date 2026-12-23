using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class PlayerInputReader : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";
    private const int AttackButton = 0;
    private const KeyCode SprintKey = KeyCode.LeftShift;
    private const KeyCode SealKey = KeyCode.E;

    public Vector3 Direction { get; private set; }
    public Vector3 Pointer { get; private set; }
    public bool SprintHeld { get; private set; }
    public float Scroll { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool SealPressed { get; private set; }

    private void Update()
    {
        Direction = Vector3.ClampMagnitude(new Vector3(
            Input.GetAxisRaw(HorizontalAxis), 0f, Input.GetAxisRaw(VerticalAxis)), 1f);
        Pointer = Input.mousePosition;
        SprintHeld = Input.GetKey(SprintKey);
        Scroll = Input.mouseScrollDelta.y;
        AttackPressed = Input.GetMouseButtonDown(AttackButton);
        SealPressed = Input.GetKeyDown(SealKey);
    }

    private void OnDisable()
    {
        Direction = Vector3.zero;
        SprintHeld = false;
        Scroll = 0f;
        AttackPressed = false;
        SealPressed = false;
    }
}