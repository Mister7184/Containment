using UnityEngine;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(MeshRenderer))]
public sealed class AnomalySurface : MonoBehaviour
{
    private static readonly int FieldHash =
        Shader.PropertyToID("_Field");

    private static readonly int GridHash =
        Shader.PropertyToID("_Grid");

    private Texture2D _field;
    private Material _material;

    private Bounds _bounds;

    private bool _isDirty;

    public void Initialize(Bounds bounds)
    {
        _bounds = bounds;

        int width = Mathf.RoundToInt(_bounds.size.x) + 2;
        int height = Mathf.RoundToInt(_bounds.size.z) + 2;

        _field = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false,
            true);

        _field.filterMode = FilterMode.Bilinear;
        _field.wrapMode = TextureWrapMode.Clamp;

        _field.SetPixels32(new Color32[width * height]);

        _field.Apply(false, false);

        _material = GetComponent<MeshRenderer>().material;

        _material.SetTexture(FieldHash, _field);

        Vector4 grid = new Vector4(
            _bounds.min.x,
            _bounds.min.z,
            1f / width,
            1f / height);

        _material.SetVector(GridHash, grid);
    }

    private void LateUpdate()
    {
        if (_isDirty == false)
            return;

        _field.Apply(false, false);

        _isDirty = false;
    }

    private void OnDestroy()
    {
        if (_field != null)
            Destroy(_field);

        if (_material != null)
            Destroy(_material);
    }

    public void Paint(
        Vector3 worldPosition,
        AnomalyState state,
        float strength = 1f)
    {
        int x = Mathf.FloorToInt(
            worldPosition.x - _bounds.min.x) + 1;

        int y = Mathf.FloorToInt(
            worldPosition.z - _bounds.min.z) + 1;

        if (x <= 0 || x >= _field.width - 1 ||
            y <= 0 || y >= _field.height - 1)
            return;

        strength = Mathf.Clamp01(strength);

        Color color = state switch
        {
            AnomalyState.Infected =>
                new Color(strength, 0f, 0f, 1f),

            AnomalyState.Critical =>
                new Color(0f, strength, 0f, 1f),

            AnomalyState.Spawning =>
                new Color(0f, 0f, strength, 1f),

            _ => Color.black
        };

        _field.SetPixel(x, y, color);

        _isDirty = true;
    }
}