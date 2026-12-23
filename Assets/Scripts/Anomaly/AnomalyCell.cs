using UnityEngine;

[RequireComponent(typeof(Health), typeof(BoxCollider), typeof(AnomalyCellView))]
public sealed class AnomalyCell : MonoBehaviour
{
    [SerializeField, Min(1)] private int _infectedHealth = 1;
    [SerializeField, Min(0.1f)] private float _infectedDuration = 5f;
    [SerializeField, Min(1)] private int _criticalHealth = 3;
    [SerializeField, Min(0.1f)] private float _criticalDuration = 3f;
    [SerializeField, Min(1)] private int _spawningHealth = 5;
    [SerializeField, Min(0.1f)] private float _spawnInterval = 6f;
    [SerializeField, Min(0.1f)] private float _residueDuration = 4f;

    private Health _health;
    private BoxCollider _hurtbox;
    private AnomalyCellView _view;
    private float _duration;
    private float _remainingTime;

    public AnomalyState State { get; private set; }
    public bool IsAlive => _health.IsAlive;
    public bool IsExpired => State == AnomalyState.Residue && _remainingTime <= 0f;

    // Пул вызывает этот метод на неактивном префабе, в том числе до Awake.
    public void Initialize(AnomalySurface surface, WorldVfx vfx)
    {
        if (_view == null)
            _view = GetComponent<AnomalyCellView>();

        _view.Initialize(surface, vfx);
    }

    private void Awake()
    {
        _health = GetComponent<Health>();
        _hurtbox = GetComponent<BoxCollider>();
        //_hurtbox.isTrigger = true;
        _hurtbox.center = Vector3.up * 0.6f;
        _hurtbox.size = new Vector3(0.9f, 1.2f, 0.9f);
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
        _health.Damaged += _view.ShowDamage;
        _health.Changed += _view.ShowHealth;
        Enter(AnomalyState.Infected, _infectedHealth, _infectedDuration);
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
        _health.Damaged -= _view.ShowDamage;
        _health.Changed -= _view.ShowHealth;
    }

    public bool Tick(float deltaTime)
    {
        if (State == AnomalyState.Sealed)
            return false;

        _remainingTime -= deltaTime;
        if (_remainingTime > 0f)
        {
            _view.Tick(State, _remainingTime, _duration, deltaTime);
            return false;
        }

        switch (State)
        {
            case AnomalyState.Infected:
                _hurtbox.isTrigger = false;
                Enter(AnomalyState.Critical, _criticalHealth, _criticalDuration);
                return false;

            case AnomalyState.Critical:
                _hurtbox.isTrigger = false;
                Enter(AnomalyState.Spawning, _spawningHealth, _spawnInterval);
                return true;

            case AnomalyState.Spawning:
                _hurtbox.isTrigger = true;
                _remainingTime = _duration;
                _view.Tick(State, _remainingTime, _duration, deltaTime);
                return true;
            default:
                return false;
        }
    }

    public bool TrySeal()
    {
        if (State != AnomalyState.Residue || IsExpired)
            return false;

        Enter(AnomalyState.Sealed, 0, 0f);
        return true;
    }

    private void Enter(AnomalyState state, int health, float duration)
    {
        State = state;
        _remainingTime = _duration = duration;
        _hurtbox.enabled = health > 0;
        if (health > 0)
            _health.ResetTo(health);

        _view.ShowState(state, IsAlive);
    }

    private void OnDied() => Enter(AnomalyState.Residue, 0, _residueDuration);
}