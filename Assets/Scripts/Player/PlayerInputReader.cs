using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class PlayerInputReader : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";
    private const int AttackButton = 0;
    private const KeyCode SealKey = KeyCode.E;

    public Vector3 Direction { get; private set; }
    public Vector3 Pointer { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool SealPressed { get; private set; }

    private void Update()
    {
        Direction = Vector3.ClampMagnitude(new Vector3(
            Input.GetAxisRaw(HorizontalAxis), 0f, Input.GetAxisRaw(VerticalAxis)), 1f);
        Pointer = Input.mousePosition;
        AttackPressed = Input.GetMouseButtonDown(AttackButton);
        SealPressed = Input.GetKeyDown(SealKey);
        
        Debug.Log(AttackPressed);
    }

    private void OnDisable()
    {
        Direction = Vector3.zero;
        AttackPressed = false;
        SealPressed = false;
    }
}