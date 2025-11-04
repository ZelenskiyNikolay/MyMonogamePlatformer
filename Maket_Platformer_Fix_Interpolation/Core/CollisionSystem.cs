using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Maket_Platformer_Fix_Interpolation
{
    public class CollisionSystem
    {
        private Player _player;
        private List<Enemy> _enemies;

        public CollisionSystem(Player player, List<Enemy> enemies)
        {
            _player = player;
            _enemies = enemies;

            EventManager.Instance.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            EventManager.Instance.Subscribe<PlayerAttackEvent>(OnPlayerAttack);
            EventManager.Instance.Subscribe<EnemyDamagedEvent>(OnEnemyDamaged);
        }
        private void OnPlayerAttack(PlayerAttackEvent e)
        {
            Rectangle attackRect = e.Player.Rect;

            // увеличим зону атаки, как в твоем Animator.Draw()
            attackRect = new Rectangle(attackRect.X - 18, attackRect.Y, attackRect.Width + 29, attackRect.Height);

            foreach (var enemy in _enemies)
            {
                if (attackRect.Intersects(enemy.Rect))
                {
                    // направление отбрасывания
                    Vector2 direction = (enemy.Rect.Center.X < e.Player.Rect.Center.X)
                        ? new Vector2(-1f, 0f)
                        : new Vector2(1f, 0f);

                    // сила — не скорость, а просто коэффициент для визуального эффекта
                    Vector2 knockbackForce = direction * 3f; // можно подстроить


                    EventManager.Instance.Trigger(new EnemyDamagedEvent(enemy, knockbackForce, 10));

                }
            }
        }
        public void AddEnemy(Enemy enemy) { _enemies.Add(enemy); }
        private void OnPlayerDamaged(PlayerDamagedEvent e)
        {
            e.Player.TakeDamage(e.Damage, e.Knockback);
        }
        private void OnEnemyDamaged(EnemyDamagedEvent e)
        {
            e.Enemy.TakeDamage(e.Damage, e.Knockback);
        }
        public void Update()
        {
            CheckPlayerEnemyCollision();
        }
        private void CheckPlayerEnemyCollision()
        {
            foreach (var enemy in _enemies)
            {
                if (_player.state != State.ATTACK && _player.Rect.Intersects(enemy.Rect))
                {
                    Vector2 knockback;

                    if (_player.Rect.Center.X < enemy.Rect.Center.X)
                        knockback = new Vector2(-10f, -10f);
                    else
                        knockback = new Vector2(10f, 10f);

                    // Создаём событие урона
                    EventManager.Instance.Trigger(new PlayerDamagedEvent(_player, knockback, enemy.Damage));
                }
            }
        }

    }


}



