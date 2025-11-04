using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;


namespace Maket_Platformer_Fix_Interpolation
{
    public enum State
    {
        STOP,
        MOVE_LEFT,
        MOVE_RIGHT,
        MOVE_UP,
        MOVE_DOWN,
        ATTACK
    }
    public enum AnimName
    {
        IDEL = 0,
        RUN = 1,
        ATTACK = 2
    }
    public class Player : Sprite
    {
        private const float JumpForce = -13f;
        public bool OnGround;
        private bool _doubbleJump = false;

        public State state;
        public AnimName AnimName;
        //public Rectangle DestRect;
        public Animator Animator;
        public bool ClipScreen { get; set; }
        public State Mov_rotation { get; set; }
        public bool Rotation { get; set; }

        private Vector2 _spawnPoint;
        private TileMap _tileMap;
        private float _fallLimit = 200; // ������� �������� ���� ����� ������� ��������
        public int Health { get; private set; } = 100;
        private float _damageCooldown; // таймер неуязвимости
        //private const float InvulnerabilityDuration = 1.0f; // ������� ������������

        private const float accel = 0.2f;
        private const float maxSpeed = 5f;
        private const float friction = 0.8f;

        public bool Attack { 
            get 
            {
                if(state == State.ATTACK)
                    return true;
                else return false;
            } 
        }
        /// <summary>
        /// переменные интерполяции
        /// </summary>
        public Vector2 PreviousPosition { get; set;}
        /// <summary>
        /// переменные интерполяции
        /// </summary>
        public Vector2 CurrentPosition { get; set; }



        public Player(Texture2D texture, Rectangle rect, Rectangle srect,ref TileMap tileMap) : base(texture, rect, srect)
        {
            state = State.STOP;
            ClipScreen = false;
            Animator = new();
            //DestRect = rect;
            Mov_rotation = State.MOVE_RIGHT;
            _spawnPoint = new Vector2(rect.X,rect.Y);
            _tileMap = tileMap;

            
        }
        public override void Update(KeyboardState keystate, float dt)
        {
            PreviousPosition =  CurrentPosition;
            
            if (_damageCooldown > 0)
                _damageCooldown -= dt;


            if (keystate.IsKeyDown(Keys.Right))
            {
                Velocity.X += accel;
                if (Velocity.X > maxSpeed) Velocity.X = maxSpeed;
                state = State.MOVE_RIGHT;
            }
            else if (keystate.IsKeyDown(Keys.Left))
            {
                Velocity.X -= accel;
                if (Velocity.X < -maxSpeed) Velocity.X = -maxSpeed;
                state = State.MOVE_LEFT;
            }
            else
            {
                Velocity.X *= friction;
                if (Math.Abs(Velocity.X) < 0.1f) Velocity.X = 0;
                state = State.STOP;
            }



            if (keystate.IsKeyDown(Keys.Up) && OnGround)
            {
                Velocity.Y = JumpForce;
                OnGround = false;
                _doubbleJump = false;
            }
            if (keystate.IsKeyDown(Keys.Up) && !OnGround && Velocity.Y > 4 && !_doubbleJump)
            {
                Velocity.Y = JumpForce;
                OnGround = false;
                _doubbleJump = true;
            }
            // ����������
            Velocity.Y += 0.5f; // ��������� ����
            if (Velocity.Y > 5) Velocity.Y = 5; // ����� �������� �������

            if (keystate.IsKeyDown(Keys.Space)) 
            {
                state = State.ATTACK;
                // Генерируем событие атаки
                EventManager.Instance.Trigger(new PlayerAttackEvent(this));
            }

            // ---- поворот персонажа ----
            if (state == State.MOVE_RIGHT || state == State.MOVE_LEFT)
            {
                if (state != Mov_rotation)
                {
                    Mov_rotation = state;
                    Rotation = !Rotation;
                }
            }

            // ---- статусы ----
            switch (state)
            {
                case State.MOVE_RIGHT:
                case State.MOVE_LEFT:
                case State.MOVE_DOWN:
                case State.MOVE_UP:
                    AnimName = AnimName.RUN;
                    break;

                case State.STOP:
                    AnimName = AnimName.IDEL;
                    break;

                case State.ATTACK:
                    AnimName = AnimName.ATTACK;
                    break;
            }
            if (OnGround)
                _doubbleJump = false;

            
            Animator.Update(Animator.Animations[(int)AnimName]);


            Rect = _tileMap.UpdateCollision(Rect, ref Velocity, ref OnGround);

            CurrentPosition = new Vector2(Rect.X, Rect.Y);

            // === проверка падения за карту ===
            if (Rect.Y > _tileMap.ReturnSizeMapY() + _fallLimit)
            {
                EventManager.Instance.Trigger(new PlayerFellEvent(this));
            }
            if (keystate.IsKeyDown(Keys.D))
            {
                EventManager.Instance.Trigger(new PlayerDiedEvent(this));
            }
        }
        public void TakeDamage(int amount, Vector2 knockbackDirection)
        {
            if (_damageCooldown > 0) return; // ещё не прошло время защиты

            Health -= amount;

            if (knockbackDirection.X > 10) knockbackDirection.X = 10f;
            else if (knockbackDirection.X < -10) knockbackDirection.X = -10f;
            // отброс ударом игрока
            Velocity.X = 0;

            Velocity = new Vector2(knockbackDirection.X, knockbackDirection.Y);

            // проверка здоровья
            if (Health <= 0)
            {
                EventManager.Instance.Trigger(new PlayerDiedEvent(this));
            }
            _damageCooldown = 0.4f;
        }
        public void Respawn()
        {
            Rect = new Rectangle((int)_spawnPoint.X, (int)_spawnPoint.Y, Rect.Width, Rect.Height);
            Velocity = Vector2.Zero;
            OnGround = false;
            _doubbleJump = false;
            Health = 100;
        }
        public void Draw(SpriteBatch spriteBatch,GraphicsDevice graphicsDevice,float alpha)
        {
            Animator.Draw(spriteBatch,PreviousPosition,CurrentPosition,Rect,Rotation,Attack,
              alpha,Animator.Animations[(int)AnimName]);
        }
    }
}


