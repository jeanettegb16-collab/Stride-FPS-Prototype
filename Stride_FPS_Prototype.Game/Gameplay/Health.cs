// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Engine;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// Vida configurable. Se puede adjuntar a cualquier entidad que pueda recibir daño.
    /// </summary>
    public class Health : SyncScript
    {
        [Display("Max Health")]
        public float MaxHealth { get; set; } = 100f;

        [Display("Current Health")]
        public float CurrentHealth { get; set; } = 100f;

        [Display("Invincible")]
        public bool IsInvincible { get; set; }

        [Display("Regenerate Per Second")]
        public float RegeneratePerSecond { get; set; }

        [Display("Regenerate Delay")]
        public float RegenerateDelay { get; set; } = 5f;

        public event Action<float> Damaged;
        public event Action<float> Healed;
        public event Action Died;
        public event Action Revived;

        private float regenerateTimer;

        public bool IsDead => CurrentHealth <= 0f;

        public override void Start()
        {
            base.Start();
            CurrentHealth = MaxHealth;
        }

        public override void Update()
        {
            if (RegeneratePerSecond <= 0f || IsDead || CurrentHealth >= MaxHealth)
                return;

            var deltaTime = (float)Game.UpdateTime.Elapsed.TotalSeconds;
            regenerateTimer -= deltaTime;
            if (regenerateTimer > 0f)
                return;

            regenerateTimer = RegenerateDelay;
            Heal(RegeneratePerSecond * deltaTime);
        }

        public void ApplyDamage(float amount)
        {
            if (amount <= 0f || IsInvincible || IsDead)
                return;

            CurrentHealth = Math.Max(0f, CurrentHealth - amount);
            regenerateTimer = RegenerateDelay;
            Damaged?.Invoke(amount);

            if (IsDead)
                Died?.Invoke();
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || IsDead)
                return;

            var before = CurrentHealth;
            CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
            if (CurrentHealth > before)
                Healed?.Invoke(CurrentHealth - before);
        }

        public void Revive()
        {
            CurrentHealth = MaxHealth;
            Revived?.Invoke();
        }
    }
}
