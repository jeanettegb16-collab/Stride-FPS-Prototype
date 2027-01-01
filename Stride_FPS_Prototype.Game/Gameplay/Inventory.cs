// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using System.Collections.Generic;
using Stride.Core;
using Stride.Engine;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// Inventario del jugador: llaves (keycards) y munición.
    /// </summary>
    public class Inventory : SyncScript
    {
        [Display("Max Ammo")]
        public int MaxAmmo { get; set; } = 120;

        [Display("Start Ammo")]
        public int StartAmmo { get; set; } = 60;

        [Display("Ammo")]
        public int Ammo { get; set; } = 60;

        [Display("Max Keycards")]
        public int MaxKeycards { get; set; } = 8;

        public List<string> Keycards { get; } = new List<string>();

        public event Action<string> KeycardAdded;
        public event Action<string> KeycardRemoved;
        public event Action<int> AmmoChanged;

        public override void Start()
        {
            base.Start();
            Ammo = Math.Min(StartAmmo, MaxAmmo);
        }

        public override void Update()
        {
        }

        public bool AddKeycard(string keycardId)
        {
            if (string.IsNullOrEmpty(keycardId) || Keycards.Contains(keycardId) || Keycards.Count >= MaxKeycards)
                return false;

            Keycards.Add(keycardId);
            KeycardAdded?.Invoke(keycardId);
            return true;
        }

        public bool HasKeycard(string keycardId)
        {
            return !string.IsNullOrEmpty(keycardId) && Keycards.Contains(keycardId);
        }

        public bool RemoveKeycard(string keycardId)
        {
            if (!Keycards.Remove(keycardId))
                return false;

            KeycardRemoved?.Invoke(keycardId);
            return true;
        }

        public void AddAmmo(int amount)
        {
            if (amount <= 0)
                return;

            var before = Ammo;
            Ammo = Math.Min(MaxAmmo, Ammo + amount);
            if (Ammo != before)
                AmmoChanged?.Invoke(Ammo);
        }

        public bool TryUseAmmo(int amount)
        {
            if (amount <= 0 || Ammo < amount)
                return false;

            Ammo -= amount;
            AmmoChanged?.Invoke(Ammo);
            return true;
        }
    }
}
