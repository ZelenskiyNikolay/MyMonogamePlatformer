using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Maket_Platformer_Fix_Interpolation
{
    public class Enemy : Sprite
    {
        public bool OnGround;
        private TileMap _tileMap;
        public int Damage { get; set; } = 5;
        public int Health { get; set; } = 30;
        private float _jumpTimer;
        private int _jumpCount;
        private bool _isJumping;

        private float _damageCooldown; // таймер неуязвимости

        private int _bounceCount;
        private float _bounceTime;
        private float _originalY;

        private Vector2 _knockbackForce;
        private float _knockbackTimer;
        private bool _isHit;


        public Enemy(Texture2D texture, Rectangle rect, Rectangle srect,ref TileMap tileMap) : base(texture, rect, srect)
        {
            OnGround = false;
            _tileMap = tileMap;
            EventManager.Instance.Subscribe<EnemyDamagedEvent>(OnEnemyDamaged);
        }
        public override void Update(float dt)
        {
            if (_damageCooldown > 0)
                _damageCooldown -= dt;

            // Гравитация
            Velocity.Y += 0.5f; // ускорение вниз
            if (Velocity.Y > 5) Velocity.Y = 5; // лимит скорости падения

            if (Velocity.X == 0 && OnGround)
            {
                Velocity.X = Random.Shared.Next(2) == 0 ? -1.0f : 1.0f;
            }

            Rect = _tileMap.UpdateCollision(Rect, ref Velocity, ref OnGround);
            if (OnGround)
            {
                // если упёрся в стену — разворачиваемся
                if (_tileMap.HasWallAhead(Rect, Velocity))
                    Velocity.X *= -1;

                // если впереди обрыв — тоже разворот
                if (!_tileMap.HasGroundBelow(Rect, Velocity))
                   Velocity.X *= -1;
            }

            if (_isHit)
            {
                if (_knockbackTimer > 0)
                {
                    _knockbackTimer -= dt;

                    // ослабляем силу пропорционально оставшемуся времени
                    float factor = MathF.Max(_knockbackTimer, 0f); // чем меньше — тем слабее
                    Vector2 velocity = _knockbackForce * factor;

                    // обновляем позицию врага с учетом коллизий
                    Rect = _tileMap.UpdateCollision(Rect, ref velocity, ref OnGround);

                    // если столкнулись с чем-то по горизонтали, прекращаем отброс
                    if (velocity.X == 0)
                    {
                        _knockbackTimer = 0;
                        _isHit = false;
                    }
                }

                // Подпрыгивание (эффект дрожания)
                if (_bounceCount > 0)
                {
                    _bounceTime -= dt;
                    if (_bounceTime <= 0)
                    {
                        Rect = new Rectangle(Rect.X, Rect.Y - 10, Rect.Width, Rect.Height);
                        _bounceTime = 0.1f;
                        _bounceCount--;
                    }
                }
                else
                {
                    _isHit = false; // эффект закончился
                }
            }
            if (Rect.Y > _tileMap.ReturnSizeMapY())
            {
                Respawn();
            }
        }
        public void OnEnemyDamaged(EnemyDamagedEvent e)
        {
            if (e.Enemy != this) return;

            // Начинаем подпрыгивать
            _isJumping = true;
            _jumpCount = 0;
            _jumpTimer = 0.0f;
        }
        public void TakeDamage(int damage, Vector2 knockback)
        {
            if (_damageCooldown > 0) return; // ещё не прошло время защиты

            Health -= damage;
            if (Health < 0) Health = 0;

            // Оставляем только горизонтальное смещение
            _knockbackForce = new Vector2(knockback.X, 0);
            _knockbackTimer = 2f;//0.5f;
            _isHit = true;

            // "дрожь" или легкие прыжки на месте
            _bounceTime = 0.1f;
            _bounceCount = 3;

            _damageCooldown = 0.3f; // 300 мс неуязвимости — можно подстроить

            if (Health == 0)
                Respawn();
        }
        public void Respawn()
        {
            OnGround = false;
            Rect.X = Random.Shared.Next(0, (int)_tileMap.ReturnSizeMapX());
            Rect.Y = 0;
            Health = 30;
            Velocity.X = 0;
            _knockbackForce.X = 0;
            _knockbackTimer = 0;
        }
        public new void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}

