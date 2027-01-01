// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Events;
using Stride.Physics;
using Stride_FPS_Prototype.Player;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// Escalera: mientras el jugador está dentro del radio, el movimiento vertical lo controla la escalera.
    /// </summary>
    public class Ladder : SyncScript
    {
        [Display("Radius")]
        public float Radius { get; set; } = 1.2f;

        [Display("Climb Speed")]
        public float ClimbSpeed { get; set; } = 4f;

        [Display("Require Input")]
        public bool RequireInput { get; set; } = true;

        private readonly EventReceiver<Vector3> moveDirectionEvent = new EventReceiver<Vector3>(PlayerInput.MoveDirectionEventKey);

        public override void Update()
        {
            var player = GameState.PlayerEntity;
            if (player == null)
                return;

            var playerPosition = player.Transform.WorldMatrix.TranslationVector;
            var ladderPosition = Entity.Transform.WorldMatrix.TranslationVector;

            var horizontal = new Vector3(playerPosition.X - ladderPosition.X, 0, playerPosition.Z - ladderPosition.Z);
            if (horizontal.Length() > Radius)
                return;

            var character = player.Get<CharacterComponent>();
            if (character == null)
                return;

            Vector3 moveDirection;
            moveDirectionEvent.TryReceive(out moveDirection);

            var vertical = RequireInput ? moveDirection.Y : 1f;
            character.SetVelocity(new Vector3(0, vertical * ClimbSpeed, 0));
        }
    }
}
