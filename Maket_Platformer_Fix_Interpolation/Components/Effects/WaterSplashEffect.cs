using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Maket_Platformer_Fix_Interpolation
{
    public class WaterSplashEffect : IScreenEffect
    {
        private Texture2D _texture;
        private float _height;
        private bool _rising;
        private bool _active;
        private float _speed;
        private Color _color;
        private bool _hasRespawned;
        public Action onComplete;

        public bool IsActive => _active;

        public WaterSplashEffect(GraphicsDevice graphicsDevice, Action onComplete =null, float speed = 200f)
        {
            _texture = new Texture2D(graphicsDevice, 1, 1);
            _texture.SetData(new[] { Color.White });
            _speed = speed;
            _color = new Color(0, 100, 255, 180); // ������ ����� �������������� ����
            this.onComplete = onComplete;
        }

        public void Start()
        {
            _active = true;
            _rising = true;
            _height = 0;
            _hasRespawned = false;
        }

        public void Update(float dt)
        {
            if (!_active) return;

            if (_rising)
            {
                _height += _speed * dt;
                if (_height >= 800) // ����� ����������
                {
                    _height = 800;
                    _rising = false;
                }
            }
            else
            {
                _height -= _speed * dt;
                if (!_hasRespawned && _height <= 400)
                {
                    onComplete?.Invoke();
                    _hasRespawned = !_hasRespawned;
                }
                if (_height <= 0)
                {
                    _height = 0;
                    _active = false; // ������ ��������
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            if (!_active) return;

            var vp = graphicsDevice.Viewport;
            var rect = new Rectangle(0, vp.Height - (int)_height, vp.Width, (int)_height);
            spriteBatch.Draw(_texture, rect, _color);
        }
    }
}

