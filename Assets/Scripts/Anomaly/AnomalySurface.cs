using UnityEngine;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public sealed class AnomalySurface : MonoBehaviour
{
    private static readonly int FieldHash =
        Shader.PropertyToID("_Field");

    private static readonly int GridHash =
        Shader.PropertyToID("_Grid");

    [SerializeField, Range(0, 12)] private int _segmentsPerCell;
    private Mesh _reliefMesh;
    private Texture2D _field;
    private Material _material;

    private Bounds _bounds;

    private bool _isDirty;

    public void Initialize(Bounds bounds)
    {
        _bounds = bounds;
        if (_segmentsPerCell > 0)
            BuildGrid(bounds, _segmentsPerCell);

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
        if (_reliefMesh != null)
            Destroy(_reliefMesh);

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

    // Создаётся один раз. Вершины стоят на плоскости, высоту задаёт шейдер.
    private void BuildGrid(Bounds board, int segments)
    {
        int nx = Mathf.Max(1, Mathf.RoundToInt(board.size.x) * segments);
        int nz = Mathf.Max(1, Mathf.RoundToInt(board.size.z) * segments);
        int stride = nx + 1;
        Vector3[] vertices = new Vector3[stride * (nz + 1)];
        int[] triangles = new int[nx * nz * 6];
        int i = 0;
        Vector3 origin = new Vector3(board.min.x, board.max.y + 0.008f, board.min.z);
        for (int z = 0; z <= nz; z++)
        {
            for (int x = 0; x <= nx; x++)
            {
                int a = z * stride + x;
                Vector3 world = origin + new Vector3(
                    x * board.size.x / nx, 0f, z * board.size.z / nz);
                vertices[a] = transform.InverseTransformPoint(world);
                if (x == nx || z == nz)
                    continue;

                triangles[i++] = a;
                triangles[i++] = a + stride;
                triangles[i++] = a + 1;
                triangles[i++] = a + 1;
                triangles[i++] = a + stride;
                triangles[i++] = a + stride + 1;
            }
        }

        _reliefMesh = new Mesh { name = "Anomaly surface" };
        if (vertices.Length > 65535)
            _reliefMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        _reliefMesh.vertices = vertices;
        _reliefMesh.triangles = triangles;
        _reliefMesh.RecalculateBounds();
        Bounds bounds = _reliefMesh.bounds;
        bounds.Encapsulate(bounds.max + transform.InverseTransformVector(Vector3.up * 0.5f));
        _reliefMesh.bounds = bounds;
        GetComponent<MeshFilter>().sharedMesh = _reliefMesh;
    }
}