// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Physics;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// IA mínima de enemigo: detecta al jugador, lo persigue y lo daña por contacto.
    /// Requiere un Health en la misma entidad y un CharacterComponent o RigidbodyComponent para moverse.
    /// </summary>
    public class EnemyController : SyncScript
    {
        [Display("Move Speed")]
        public float MoveSpeed { get; set; } = 3f;

        [Display("Detection Range")]
        public float DetectionRange { get; set; } = 15f;

        [Display("Attack Range")]
        public float AttackRange { get; set; } = 2.5f;

        [Display("Attack Damage")]
        public float AttackDamage { get; set; } = 10f;

        [Display("Attack Cooldown")]
        public float AttackCooldown { get; set; } = 1f;

        [Display("Score On Death")]
        public int ScoreOnDeath { get; set; } = 1;

        [Display("Despawn On Death")]
        public bool DespawnOnDeath { get; set; } = true;

        public bool IsChasing { get; private set; }

        private Health health;
        private CharacterComponent character;
        private RigidbodyComponent rigidBody;
        private float attackTimer;

        public override void Start()
        {
            base.Start();
            health = Entity.Get<Health>();
            character = Entity.Get<CharacterComponent>();
            rigidBody = Entity.Get<RigidbodyComponent>();

            if (health != null)
                health.Died += OnDied;
        }

        public override void Update()
        {
            if (health != null && health.IsDead)
                return;

            var player = GameState.PlayerEntity;
            if (player == null)
                return;

            var deltaTime = (float)Game.UpdateTime.Elapsed.TotalSeconds;
            attackTimer = Math.Max(0f, attackTimer - deltaTime);

            var toPlayer = player.Transform.WorldMatrix.TranslationVector - Entity.Transform.WorldMatrix.TranslationVector;
            var distance = toPlayer.Length();

            IsChasing = distance <= DetectionRange;
            if (!IsChasing)
                return;

            var direction = distance > 0.0001f ? Vector3.Normalize(toPlayer) : Vector3.Zero;

            if (character != null)
                character.SetVelocity(direction * MoveSpeed);
            else if (rigidBody != null)
            {
                rigidBody.Activate();
                rigidBody.LinearVelocity = direction * MoveSpeed;
            }

            if (distance > AttackRange || attackTimer > 0f)
                return;

            attackTimer = AttackCooldown;
            var playerHealth = player.Get<Health>();
            playerHealth?.ApplyDamage(AttackDamage);
        }

        private void OnDied()
        {
            if (ScoreOnDeath > 0)
                GameState.AddScore(ScoreOnDeath);

            GameState.AddKill();

            if (DespawnOnDeath)
                Entity.Scene = null;
        }
    }
}
