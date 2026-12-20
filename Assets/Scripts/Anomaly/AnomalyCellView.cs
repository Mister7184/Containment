using UnityEngine;

public sealed class AnomalyCellView : MonoBehaviour
{
    private const float BarWidth = 0.8f;

    [SerializeField] private MeshRenderer _energyMark;
    [SerializeField] private Transform _healthBar;
    [SerializeField] private Transform _timerBar;

    [Header("Materials")]
    [SerializeField] private Material _residueMaterial;
    [SerializeField] private Material _sealedMaterial;

    [Header("Growth")]
    [SerializeField, Min(0.05f)] private float _appearanceDuration = 0.4f;

    private AnomalySurface _surface;
    private WorldVfx _vfx;
    private float _effectTimer;

    private Vector3 EffectPosition => transform.position + Vector3.up * 0.12f;

    public void Initialize(AnomalySurface surface, WorldVfx vfx)
    {
        _surface = surface;
        _vfx = vfx;
    }

    public void ShowState(AnomalyState state, bool alive)
    {
        _effectTimer = 0f;
        _energyMark.enabled = !alive;
        _healthBar.gameObject.SetActive(alive);
        _timerBar.gameObject.SetActive(state != AnomalyState.Sealed);
        SetBarWidth(_timerBar, 1f);
        _surface.Paint(transform.position, state, state == AnomalyState.Infected ? 0.62f : 1f);
        PlayStateEffect(state);
    }

    public void ShowHealth(int current, int max)
    {
        SetBarWidth(_healthBar, max > 0 ? (float)current / max : 0f);
    }

    public void Tick(AnomalyState state, float remaining, float duration, float deltaTime)
    {
        SetBarWidth(_timerBar, remaining / duration);
        float age = duration - remaining;
        if (state == AnomalyState.Infected && age - deltaTime <= _appearanceDuration)
        {
            float strength = Mathf.Lerp(0.62f, 1f, age / _appearanceDuration);
            _surface.Paint(transform.position, state, strength);
        }

        UpdateEffects(state, remaining, deltaTime);
    }

    public void ShowDamage(Vector3 sourcePosition)
    {
        _vfx.Burst(
            EffectPosition,
            Color.white,
            6,
            2.5f,
            0.18f,
            0.07f);
    }

    private void SetBarWidth(Transform bar, float value)
    {
        float width = Mathf.Clamp01(value) * BarWidth;

        Vector3 scale = bar.localScale;
        scale.x = width;

        bar.localScale = scale;

        Vector3 position = bar.localPosition;
        position.x = (width - BarWidth) * 0.5f;

        bar.localPosition = position;
    }

    private void PlayStateEffect(AnomalyState state)
    {
        switch (state)
        {
            case AnomalyState.Infected:

                _vfx.Ring(
                    EffectPosition,
                    new Color(0.65f, 0.1f, 1f),
                    10, 0.12f, 0.8f, 0.35f, 0.055f);

                break;

            case AnomalyState.Critical:

                _vfx.Burst(
                    EffectPosition,
                    new Color(1f, 0.45f, 0.05f),
                    12, 1.8f, 0.35f, 0.08f);

                break;

            case AnomalyState.Spawning:

                _vfx.Ring(
                    EffectPosition,
                    Color.red,
                    18, 0.2f, 1.5f, 0.3f, 0.08f);

                break;

            case AnomalyState.Residue:

                _energyMark.sharedMaterial =
                    _residueMaterial;

                _vfx.Burst(
                    EffectPosition,
                    Color.yellow,
                    20, 2.5f, 0.4f, 0.09f);

                break;

            case AnomalyState.Sealed:

                _energyMark.sharedMaterial =
                    _sealedMaterial;

                _vfx.Ring(
                    EffectPosition,
                    Color.cyan,
                    24, 0.12f, 2.2f, 0.35f, 0.08f);

                break;
        }
    }

    private void UpdateEffects(AnomalyState state, float remaining, float deltaTime)
    {
        _effectTimer -= deltaTime;

        if (_effectTimer > 0f)
            return;

        switch (state)
        {
            case AnomalyState.Infected:

                _effectTimer = 1.2f;

                _vfx.Burst(
                    EffectPosition,
                    new Color(0.6f, 0.2f, 1f),
                    1, 0.35f, 0.7f, 0.06f);

                break;

            case AnomalyState.Critical:

                _effectTimer = 0.35f;

                _vfx.Burst(
                    EffectPosition,
                    new Color(1f, 0.4f, 0.1f),
                    2, 0.8f, 0.45f, 0.065f);

                break;

            case AnomalyState.Spawning:

                _effectTimer = remaining < 1f
                    ? 0.1f
                    : 0.6f;

                _vfx.Burst(
                    EffectPosition,
                    Color.red,
                    2, 1.2f, 0.45f, 0.08f);

                break;

            case AnomalyState.Residue:

                _effectTimer = 0.18f;

                _vfx.Burst(
                    EffectPosition,
                    Color.yellow,
                    2, 0.5f, 0.6f, 0.06f);

                break;
        }
    }
}
