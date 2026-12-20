using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public sealed class WorldVfx : MonoBehaviour
{
    private ParticleSystem _particles;

    private void Awake() => _particles = GetComponent<ParticleSystem>();

    public void Burst(
        Vector3 position,
        Color color,
        int count,
        float speed,
        float lifetime,
        float size)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 direction = Random.insideUnitSphere;

            direction.y = Mathf.Abs(direction.y);

            ParticleSystem.EmitParams particle = new()
            {
                position = position,

                velocity = direction.normalized * Random.Range(speed * 0.4f, speed),

                startColor = color,

                startLifetime = Random.Range(lifetime * 0.65f, lifetime),

                startSize = Random.Range(size * 0.6f, size)
            };

            _particles.Emit(particle, 1);
        }
    }

    public void Ring(
        Vector3 position,
        Color color,
        int count,
        float radius,
        float speed,
        float lifetime,
        float size)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = 2f * Mathf.PI * i / count;

            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

            ParticleSystem.EmitParams particle = new()
            {
                position = position + direction * radius,

                velocity = direction * speed + Vector3.up * 0.3f,

                startColor = color,

                startLifetime = lifetime,

                startSize = size
            };

            _particles.Emit(particle, 1);
        }
    }
}