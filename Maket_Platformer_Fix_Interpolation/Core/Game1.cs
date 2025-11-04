using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PerformanceControl;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Maket_Platformer_Fix_Interpolation
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private GraphicsDevice _graphicsDevice;

        private PerformanceControl.PerformanceControl _performanceControl;
        /// <summary>
        /// Переменная накопления разницы между апдейтами логики и визуализации
        /// </summary>
        private double _accumulator = 0;
        private float _alpha;


        private int _screenWidth = 1024;
        private int _screenHeight = 768;

        private Camera _camera;

        //private Sprite _player;
        private TileMap _map;
        private Player _player;

        private Enemy _enemy;
        private CollisionSystem _collisionSystem;
        private const float fixedDeltaTime = 1f / 60f; // фиксированное время апдейта (60 Гц)

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphicsDevice = _graphics.GraphicsDevice;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


            _map = new();
            _map.AddTileLayer("../../../Content/Map1/Level1_mg.csv");
            _map.AddCollisionLayer("../../../Content/Map1/Level1_collisions.csv");

            _camera = new Camera(_screenWidth, _screenHeight, _map.ReturnSizeMapX() , _map.ReturnSizeMapY());
        }
        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = _screenWidth;
            _graphics.PreferredBackBufferHeight = _screenHeight;
            _graphics.SynchronizeWithVerticalRetrace = false;
            //_graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            Texture2D Temp;

            _map.TextureAtlas = Content.Load<Texture2D>("world_tileset");

            Fps.Font = Content.Load<SpriteFont>("FontFPS");

            // TODO: use this.Content to load your game content here
            _player = new Player(
                Content.Load<Texture2D>("Player"),
                new Rectangle(500, 50, 50, 50),
                new Rectangle(0, 0, 33, 33),ref _map
                );
            _enemy = new Enemy(
                Content.Load<Texture2D>("Player"),
                new Rectangle(600, 50, 30, 30),
                new Rectangle(0, 0, 33, 33),ref _map
                );


            Animator _animatorPlayer = new Animator();

            Temp = Content.Load<Texture2D>("Player/1");
  
            List<Rectangle> rectangles = new List<Rectangle>();
            for (int i = 0; i < 7; i++)
            {
                rectangles.Add(new Rectangle(32 * i, 0, 32, 37));
            }
            _animatorPlayer.LoadAnimation(rectangles, Temp);

            rectangles = new List<Rectangle>();
            Temp = Content.Load<Texture2D>("Player/2");
            for (int i = 0; i < 8; i++)
            {
                rectangles.Add(new Rectangle(38 * i, 0, 38, 37));
            }
            _animatorPlayer.LoadAnimation(rectangles, Temp);

            rectangles = new List<Rectangle>();
            Temp = Content.Load<Texture2D>("Player/3");
            for (int i = 0; i < 6; i++)
            {
                rectangles.Add(new Rectangle(61 * i, 0, 61, 37));
            }
            _animatorPlayer.LoadAnimation(rectangles, Temp);

            _player.Animator = _animatorPlayer;


            //_effects.AddEffect(new DeathFadeEffect(GraphicsDevice, _player.Respawn));
            ScreenEffectManager.Instance.AddEffect(new WaterSplashEffect(GraphicsDevice));
            ScreenEffectManager.Instance.AddEffect(new DeathFadeEffect(GraphicsDevice));
            ScreenEffectManager.Instance.AddEffect(new DamageFlashEffect());

            // TODO: use this.Content to load your game content here
            _collisionSystem = new CollisionSystem(_player, new List<Enemy>());
            _collisionSystem.AddEnemy(_enemy);
            SpriteFont temp = Content.Load<SpriteFont>("OldFont");
            _performanceControl = new PerformanceControl.PerformanceControl(this, _graphics, temp);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _performanceControl.Update(gameTime);
            _accumulator += (float)gameTime.ElapsedGameTime.TotalSeconds;

            while (_accumulator >= fixedDeltaTime)
            {
                _accumulator -= fixedDeltaTime;
                FixedUpdate(fixedDeltaTime,gameTime);
            }
            
            Fps.Update(gameTime);

            base.Update(gameTime);
        }
        private void FixedUpdate(float dt,GameTime gameTime)
        {
            // Тут логика игры, физика, движение, столкновения и т.п.
            _player.Update(Keyboard.GetState(), dt);
            _enemy.Update(dt);

            _collisionSystem.Update();
            ScreenEffectManager.Instance.Update(dt);
            _camera.Update(_player.Rect, dt);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(
               samplerState: SamplerState.PointClamp,
               transformMatrix: _camera.Transform);

            _map.Draw(_spriteBatch);

            _alpha =(float)_accumulator / fixedDeltaTime;
            _player.Draw(_spriteBatch,GraphicsDevice,_alpha);

            _enemy.Draw(_spriteBatch);

            _spriteBatch.End();

            //Вывод интерфейса 
            _spriteBatch.Begin();
            ScreenEffectManager.Instance.Draw(_spriteBatch, GraphicsDevice);
            Fps.DrawFps(_spriteBatch);
            _spriteBatch.DrawString(Fps.Font, $"HP: {_player.Health}", new Vector2(150, 0), Color.Green);
            _spriteBatch.DrawString(Fps.Font, $"HP: {(int)_player.Velocity.X} {(int)_player.Velocity.Y}", new Vector2(300, 0), Color.Red);
            _performanceControl.Draw(_spriteBatch);
            _spriteBatch.End();
           
            

            Fps.FramePrinted();
            base.Draw(gameTime);
        }
    }
}


