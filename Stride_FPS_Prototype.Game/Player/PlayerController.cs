// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Events;
using Stride.Physics;
using Stride_FPS_Prototype.Gameplay;

namespace Stride_FPS_Prototype.Player
{
    public class PlayerController : SyncScript
    {
        [Display("Run Speed")]
        public float MaxRunSpeed { get; set; } = 5;

        [Display("Sprint Multiplier")]
        public float SprintMultiplier { get; set; } = 1.6f;

        [Display("Jump Speed")]
        public float JumpSpeed { get; set; } = 5f;

        public static readonly EventKey<float> RunSpeedEventKey = new EventKey<float>();

        // This component is the physics representation of a controllable character
        private CharacterComponent character;

        private readonly EventReceiver<Vector3> moveDirectionEvent = new EventReceiver<Vector3>(PlayerInput.MoveDirectionEventKey);

        private readonly EventReceiver<bool> jumpEvent = new EventReceiver<bool>(PlayerInput.JumpEventKey);

        private readonly EventReceiver<bool> sprintEvent = new EventReceiver<bool>(PlayerInput.SprintEventKey);

        /// <summary>
        /// Called when the script is first initialized
        /// </summary>
        public override void Start()
        {
            base.Start();

            // Will search for an CharacterComponent within the same entity as this script
            character = Entity.Get<CharacterComponent>();
            if (character == null) throw new ArgumentException("Please add a CharacterComponent to the entity containing PlayerController!");

            GameState.PlayerEntity = Entity;
        }
        
        /// <summary>
        /// Called on every frame update
        /// </summary>
        public override void Update()
        {
            Move();
        }

        private void Move()
        {
            // Character speed
            Vector3 moveDirection = Vector3.Zero;
            moveDirectionEvent.TryReceive(out moveDirection);

            sprintEvent.TryReceive(out var isSprinting);
            var speed = MaxRunSpeed * (isSprinting ? SprintMultiplier : 1f);

            jumpEvent.TryReceive(out var isJumping);
            if (isJumping)
                character.SetVelocity(new Vector3(moveDirection.X * speed, JumpSpeed, moveDirection.Y * speed));
            else
                character.SetVelocity(moveDirection * speed);

            // Broadcast normalized speed
            RunSpeedEventKey.Broadcast(moveDirection.Length());
        }
    }
}
