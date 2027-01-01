// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// Recogible de llave. Se recoge por proximidad al jugador.
    /// </summary>
    public class Keycard : SyncScript
    {
        [Display("Keycard Id")]
        public string KeycardId { get; set; } = "Red";

        [Display("Pickup Radius")]
        public float PickupRadius { get; set; } = 1.5f;

        [Display("Collect Once")]
        public bool CollectOnce { get; set; } = true;

        [Display("Score On Pickup")]
        public int ScoreOnPickup { get; set; } = 1;

        public event Action<Keycard> Collected;

        private bool collected;

        public override void Update()
        {
            if (collected && CollectOnce)
                return;

            var player = GameState.PlayerEntity;
            if (player == null)
                return;

            var distance = Vector3.Distance(player.Transform.WorldMatrix.TranslationVector, Entity.Transform.WorldMatrix.TranslationVector);
            if (distance > PickupRadius)
                return;

            var inventory = player.Get<Inventory>();
            if (inventory == null || !inventory.AddKeycard(KeycardId))
                return;

            collected = true;

            if (ScoreOnPickup > 0)
                GameState.AddScore(ScoreOnPickup);

            Collected?.Invoke(this);
            if (CollectOnce)
                Entity.Scene = null;
        }
    }
}
