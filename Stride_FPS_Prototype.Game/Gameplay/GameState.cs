// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Engine;

namespace Stride_FPS_Prototype.Gameplay
{
    /// <summary>
    /// Estado global de la partida. Debe haber una única instancia en la escena.
    /// </summary>
    public class GameState : SyncScript
    {
        public static GameState Instance { get; private set; }

        public static Entity PlayerEntity { get; set; }

        [Display("Score")]
        public static int Score { get; set; }

        [Display("Kills")]
        public static int Kills { get; set; }

        public static bool IsGameOver { get; private set; }

        public static bool HasWon { get; private set; }

        public static event Action ScoreChanged;
        public static event Action GameOver;

        [Display("Target Score")]
        public int TargetScore { get; set; } = 10;

        [Display("Lose When Player Dies")]
        public bool LoseWhenPlayerDies { get; set; } = true;

        public override void Start()
        {
            base.Start();
            Instance = this;
            Score = 0;
            Kills = 0;
            IsGameOver = false;
            HasWon = false;
        }

        public override void Update()
        {
            if (IsGameOver)
                return;

            if (TargetScore > 0 && Score >= TargetScore)
            {
                HasWon = true;
                IsGameOver = true;
                GameOver?.Invoke();
                return;
            }

            if (!LoseWhenPlayerDies || PlayerEntity == null)
                return;

            var health = PlayerEntity.Get<Health>();
            if (health != null && health.IsDead)
            {
                HasWon = false;
                IsGameOver = true;
                GameOver?.Invoke();
            }
        }

        public static void AddScore(int points)
        {
            if (IsGameOver)
                return;

            Score += points;
            ScoreChanged?.Invoke();
        }

        public static void AddKill()
        {
            Kills++;
        }

        public static void Restart()
        {
            Score = 0;
            Kills = 0;
            IsGameOver = false;
            HasWon = false;
            ScoreChanged?.Invoke();
        }
    }
}
