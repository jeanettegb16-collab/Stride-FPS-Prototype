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
    /// Puerta que se abre por proximidad y requiere una keycard del inventario del jugador.
    /// </summary>
    public class Door : SyncScript
    {
        [Display("Required Keycard")]
        public string RequiredKeycard { get; set; }

        [Display("Open Distance")]
        public float OpenDistance { get; set; } = 3f;

        [Display("Close Distance")]
        public float CloseDistance { get; set; } = 4.5f;

        [Display("Open Speed")]
        public float OpenSpeed { get; set; } = 2f;

        [Display("Open Height")]
        public float OpenHeight { get; set; } = 2.5f;

        [Display("Auto Close")]
        public bool AutoClose { get; set; } = true;

        [Display("Disable Collider When Open")]
        public bool DisableColliderWhenOpen { get; set; } = true;

        private StaticColliderComponent collider;
        private Vector3 closedPosition;
        private float openness;

        public bool IsOpen => openness > 0.99f;

        public override void Start()
        {
            base.Start();
            collider = Entity.Get<StaticColliderComponent>();
            closedPosition = Entity.Transform.Position;
        }

        public override void Update()
        {
            var deltaTime = (float)Game.UpdateTime.Elapsed.TotalSeconds;

            var target = 0f;
            var player = GameState.PlayerEntity;
            if (player != null)
            {
                var distance = Vector3.Distance(player.Transform.WorldMatrix.TranslationVector, Entity.Transform.WorldMatrix.TranslationVector);
                if (distance <= OpenDistance)
                    target = IsUnlocked() ? 1f : 0f;
                else if (AutoClose && distance >= CloseDistance)
                    target = 0f;
                else
                    target = openness;
            }

            if (openness < target)
                openness = Math.Min(target, openness + OpenSpeed * deltaTime);
            else if (openness > target)
                openness = Math.Max(target, openness - OpenSpeed * deltaTime);

            Entity.Transform.Position = closedPosition + Vector3.UnitY * (openness * OpenHeight);

            if (collider != null && DisableColliderWhenOpen)
                collider.Enabled = !IsOpen;
        }

        private bool IsUnlocked()
        {
            if (string.IsNullOrEmpty(RequiredKeycard))
                return true;

            var player = GameState.PlayerEntity;
            var inventory = player?.Get<Inventory>();
            return inventory != null && inventory.HasKeycard(RequiredKeycard);
        }
    }
}
