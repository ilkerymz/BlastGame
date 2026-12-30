using System.Collections.Generic;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Small sprite particle system. One component simulates every particle of the scene in a single loop and
    /// reuses the renderers, so a burst does not allocate after the pool has warmed up.
    /// </summary>
    public sealed class BurstPlayer : MonoBehaviour
    {
        private sealed class Particle
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public BurstSettings Settings;
            public Vector3 Velocity;
            public float Spin;
            public float Size;
            public float Scale;
            public float Age;
            public float Lifetime;
        }

        private readonly List<Particle> _active = new List<Particle>();
        private readonly Stack<Particle> _free = new Stack<Particle>();
        private Material _defaultMaterial;

        public void Play(BurstSettings settings, Vector3 worldPosition, float scale)
        {
            for (int i = 0; i < settings.Count; i++)
            {
                Spawn(settings, settings.Sprites[i % settings.Sprites.Length], worldPosition, scale);
            }
        }

        private void Spawn(BurstSettings settings, Sprite sprite, Vector3 worldPosition, float scale)
        {
            Particle particle = _free.Count > 0 ? _free.Pop() : Create();
            Vector2 direction = Random.insideUnitCircle.normalized;

            particle.Settings = settings;
            particle.Scale = scale;
            particle.Age = 0f;
            particle.Lifetime = Random.Range(settings.Lifetime.x, settings.Lifetime.y);
            particle.Size = Random.Range(settings.StartSize.x, settings.StartSize.y) * scale;
            particle.Spin = Random.Range(-settings.MaxSpin, settings.MaxSpin);
            particle.Velocity = (direction * Random.Range(settings.Speed.x, settings.Speed.y) + Vector2.up * settings.UpwardSpeed) * scale;

            Vector2 offset = Random.insideUnitCircle * (settings.SpawnRadius * scale);
            particle.Transform.position = worldPosition + (Vector3)offset;
            particle.Transform.localRotation = Quaternion.Euler(0f, 0f, settings.MaxSpin > 0f ? Random.Range(0f, 360f) : 0f);
            particle.Transform.localScale = Vector3.one * particle.Size;

            particle.Renderer.sprite = sprite;
            particle.Renderer.sharedMaterial = settings.Material != null ? settings.Material : _defaultMaterial;
            particle.Renderer.sortingOrder = settings.SortingOrder;
            particle.Renderer.color = settings.Color;
            particle.Renderer.enabled = true;

            _active.Add(particle);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Particle particle = _active[i];
                particle.Age += deltaTime;

                if (particle.Age >= particle.Lifetime)
                {
                    particle.Renderer.enabled = false;
                    _active[i] = _active[_active.Count - 1];
                    _active.RemoveAt(_active.Count - 1);
                    _free.Push(particle);
                    continue;
                }

                Simulate(particle, deltaTime);
            }
        }

        private static void Simulate(Particle particle, float deltaTime)
        {
            BurstSettings settings = particle.Settings;
            float progress = particle.Age / particle.Lifetime;

            particle.Velocity += Vector3.down * (settings.Gravity * particle.Scale * deltaTime);
            particle.Transform.position += particle.Velocity * deltaTime;
            particle.Transform.Rotate(0f, 0f, particle.Spin * deltaTime);
            particle.Transform.localScale = Vector3.one * (particle.Size * Mathf.Lerp(1f, settings.EndSize, progress));

            Color color = settings.Color;
            color.a *= Mathf.Clamp01(2f - 2f * progress);
            particle.Renderer.color = color;
        }

        private Particle Create()
        {
            var particleObject = new GameObject("Particle");
            particleObject.transform.SetParent(transform, false);

            var spriteRenderer = particleObject.AddComponent<SpriteRenderer>();

            if (_defaultMaterial == null)
            {
                _defaultMaterial = spriteRenderer.sharedMaterial;
            }

            return new Particle { Transform = particleObject.transform, Renderer = spriteRenderer };
        }
    }
}