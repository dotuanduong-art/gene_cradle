using System;
using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Fixed pool of SpriteRenderers driven from plain struct arrays. Renderers are created lazily up to the pool size and recycled; a full pool drops new particles.</summary>
    public sealed class SpriteParticles : MonoBehaviour
    {
        private const float ArriveRadius = 0.3f; // homing particles count as arrived inside this distance (world units)

        private struct Particle
        {
            public bool Alive, Fade, Homing;
            public Vector2 Pos, Vel;
            public float Age, Life, Gravity, Drag;
            public Color Color;
            public Sprite[] Frames; // animated particles
            public float Fps;
            public Transform Target; // homing particles
            public float BurstTime, FlySpeed;
            public Action OnArrive;
        }

        [SerializeField] private int _poolSize;
        [SerializeField] private Material _material;

        private Particle[] _p;
        private SpriteRenderer[] _r;
        private int _created;

        private void Awake()
        {
            _p = new Particle[_poolSize];
            _r = new SpriteRenderer[_poolSize];
        }

        /// <summary>A free-flying sprite. Gravity pulls down (negative floats up); drag is 1/s.</summary>
        public void Emit(Sprite sprite, Vector2 position, Vector2 velocity, float life, float gravity, float drag, Color color, int sortingOrder, bool fadeOut)
        {
            var i = Spawn(sprite, position, color, sortingOrder, false);
            if (i < 0) return;
            _p[i].Vel = velocity;
            _p[i].Life = life;
            _p[i].Gravity = gravity;
            _p[i].Drag = drag;
            _p[i].Fade = fadeOut;
        }

        /// <summary>Plays <paramref name="frames"/> once at <paramref name="fps"/> and despawns.</summary>
        public void EmitAnimated(Sprite[] frames, float fps, Vector2 pos, bool flipX, int order)
        {
            if (frames == null || frames.Length == 0) return;
            var i = Spawn(frames[0], pos, Color.white, order, flipX);
            if (i < 0) return;
            _p[i].Frames = frames;
            _p[i].Fps = fps;
            _p[i].Life = frames.Length / fps;
        }

        /// <summary>Drifts with <paramref name="burstVelocity"/> for <paramref name="burstTime"/>, then accelerates to <paramref name="flySpeed"/> toward the target. Calls <paramref name="onArrive"/> once, then despawns.</summary>
        public void EmitHoming(Sprite sprite, Vector2 from, Vector2 burstVelocity, Transform target, float burstTime, float flySpeed, Action onArrive, int sortingOrder = 0)
        {
            var i = Spawn(sprite, from, Color.white, sortingOrder, false);
            if (i < 0) return;
            _p[i].Vel = burstVelocity;
            _p[i].Homing = true;
            _p[i].Target = target;
            _p[i].BurstTime = burstTime;
            _p[i].FlySpeed = flySpeed;
            _p[i].OnArrive = onArrive;
        }

        private int Spawn(Sprite sprite, Vector2 pos, Color color, int order, bool flipX)
        {
            var i = -1;
            for (var k = 0; k < _created; k++)
                if (!_p[k].Alive) { i = k; break; }
            if (i < 0 && _created < _poolSize)
            {
                i = _created++;
                var go = new GameObject("Particle");
                go.transform.SetParent(transform, false);
                _r[i] = go.AddComponent<SpriteRenderer>();
                _r[i].sharedMaterial = _material;
            }

            if (i < 0) return -1;
            _p[i] = new Particle { Alive = true, Pos = pos, Color = color };
            var r = _r[i];
            r.sprite = sprite;
            r.color = color;
            r.sortingOrder = order;
            r.flipX = flipX;
            r.transform.position = pos;
            r.enabled = true;
            return i;
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            for (var i = 0; i < _created; i++)
            {
                if (!_p[i].Alive) continue;
                ref var p = ref _p[i];
                p.Age += dt;
                if (p.Homing) { if (!StepHoming(ref p, dt)) { Kill(i); continue; } }
                else
                {
                    if (p.Age >= p.Life) { Kill(i); continue; }
                    p.Vel.y -= p.Gravity * dt;
                    p.Vel *= Mathf.Max(0f, 1f - p.Drag * dt);
                }

                p.Pos += p.Vel * dt;
                var r = _r[i];
                r.transform.position = p.Pos;
                if (p.Frames != null) r.sprite = p.Frames[FlipbookMath.FrameAt(p.Age, p.Fps, p.Frames.Length, false)];
                if (p.Fade) r.color = new Color(p.Color.r, p.Color.g, p.Color.b, p.Color.a * (1f - p.Age / p.Life));
            }
        }

        /// <summary>Returns false when the particle is done (arrived or its target is gone).</summary>
        private static bool StepHoming(ref Particle p, float dt)
        {
            if (p.Target == null) return false;
            if (p.Age < p.BurstTime) return true;

            var to = (Vector2)p.Target.position - p.Pos;
            var dist = to.magnitude;
            if (dist <= Mathf.Max(ArriveRadius, p.Vel.magnitude * dt))
            {
                p.OnArrive?.Invoke();
                return false;
            }

            // reaches full speed after as long as the burst lasted
            p.Vel = Vector2.MoveTowards(p.Vel, to / dist * p.FlySpeed, p.FlySpeed / p.BurstTime * dt);
            return true;
        }

        private void Kill(int i)
        {
            _r[i].enabled = false;
            _p[i] = default;
        }
    }
}
