using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace Maket_Platformer_Fix_Interpolation
{
    
    // Событие: игрок атакует
    public struct PlayerAttackEvent
    {
        public Player Player { get; }

        public PlayerAttackEvent(Player player)
        {
            Player = player;
        }
    }

    // Событие: враг получает урон
    public class EnemyDamagedEvent
    {
        public Enemy Enemy { get; }
        public Vector2 Knockback { get; }
        public int Damage { get; }

        public EnemyDamagedEvent(Enemy enemy, Vector2 knockback, int damage)
        {
            Enemy = enemy;
            Knockback = knockback;
            Damage = damage;
        }
    }

    // Событие: игрок упал
    public struct PlayerFellEvent
    {
        public Player Player;
        public PlayerFellEvent(Player player) => Player = player;
    }

    public class PlayerDiedEvent
    {
        public Player Player { get; }
        public PlayerDiedEvent(Player player) => Player = player;
    }

    // Событие: враг умер
    public struct EnemyDiedEvent
    {
        public Enemy Enemy;
        public EnemyDiedEvent(Enemy enemy) => Enemy = enemy;
    }

    // Событие: урон игроку
    public struct PlayerDamagedEvent
    {
        public Player Player { get; }
        public Vector2 Knockback { get; }
        public int Damage { get; }

        public PlayerDamagedEvent(Player player, Vector2 knockback, int damage)
        {
            Player = player;
            Knockback = knockback;
            Damage = damage;
        }
    }
}

