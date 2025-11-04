using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Maket_Platformer_Fix_Interpolation
{
    public class DamageFlashEffect : IScreenEffect
    {
        private bool _active;
        private float _alpha;
        private float _timer;
        private readonly float _duration = 0.3f;
        private Texture2D _pixel;

        public bool IsActive => _active;

        public void Start()
        {
            _active = true;
            _alpha = 0.6f;
            _timer = _duration;
        }

        public void Update(float dt)
        {
            if (!_active) return;

            _timer -= (float)dt;
            _alpha = MathHelper.Lerp(0f, 0.6f, _timer / _duration);

            if (_timer <= 0)
                _active = false;
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            if (_pixel == null)
            {
                _pixel = new Texture2D(graphicsDevice, 1, 1);
                _pixel.SetData(new[] { Color.White });
            }

            if (!_active) return;
            if (_pixel == null) return;

            int w = graphicsDevice.Viewport.Width;
            int h = graphicsDevice.Viewport.Height;
            int border = 40; // толщина красной рамки

            Color color = Color.Red * _alpha;

            // Верх
            spriteBatch.Draw(_pixel, new Rectangle(0, 0, w, border), color);
            // Низ
            spriteBatch.Draw(_pixel, new Rectangle(0, h - border, w, border), color);
            // Лево
            spriteBatch.Draw(_pixel, new Rectangle(0, border, border, h - border * 2), color);
            // Право
            spriteBatch.Draw(_pixel, new Rectangle(w - border, border, border, h - border * 2), color);
        }
    }
    // jld full screen red
    //public class DamageFlashEffect : IScreenEffect
    //{
    //    private bool _active;
    //    private float _alpha;
    //    private float _timer;
    //    private readonly float _duration = 0.3f;

    //    public bool IsActive => _active;

    //    public void Start()
    //    {
    //        _active = true;
    //        _alpha = 0.5f;
    //        _timer = _duration;
    //    }

    //    public void Update(GameTime gameTime)
    //    {
    //        if (!_active) return;

    //        _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
    //        _alpha = MathHelper.Lerp(0f, 0.5f, _timer / _duration);

    //        if (_timer <= 0)
    //            _active = false;
    //    }

    //    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    //    {
    //        if (!_active) return;

    //        Texture2D rect = new Texture2D(graphicsDevice, 1, 1);
    //        rect.SetData(new[] { Color.White });

    //        spriteBatch.Draw(rect, new Rectangle(0, 0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),
    //            Color.Red * _alpha);

    //    }
    //}
}

