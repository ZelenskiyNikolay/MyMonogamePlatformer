using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace Maket_Platformer_Fix_Interpolation
{
    public interface IScreenEffect
    {
        bool IsActive { get; }
        void Start();
        void Update(float dt);
        void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice);
    }
    internal class ScreenEffectManager
    {
        // === Singleton ===
        private static ScreenEffectManager _instance;
        public static ScreenEffectManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ScreenEffectManager();
                return _instance;
            }
        }
        private readonly List<IScreenEffect> _effects = new();

        private ScreenEffectManager()
        {
            // �������� �� ������� ������� ������
            EventManager.Instance.Subscribe<PlayerFellEvent>(OnPlayerFell);
            EventManager.Instance.Subscribe<PlayerDiedEvent>(OnPlayerDied);
            EventManager.Instance.Subscribe<PlayerDamagedEvent>(e =>
            {
                if (HasEffect<DamageFlashEffect>())
                    StartEffect<DamageFlashEffect>();
            });

        }
        private void OnPlayerFell(PlayerFellEvent e)
        {
            // ���� � ��� ���� ������ ���� � ��������� ���
            if (HasEffect<WaterSplashEffect>())
            {
                // ������� ������������ ���������
                var splash = _effects.OfType<WaterSplashEffect>().FirstOrDefault();

                if (splash != null && !splash.IsActive)
                {
                    // �������, ��� ������ ����� ���������� �������
                    splash.onComplete = () =>
                    {
                        e.Player.Respawn();
                    };

                    // ��������� ������
                    splash.Start();
                }
            }
            else
            {
                // ���� ������� ��� � ������ �������
                e.Player.Respawn();
            }
        }
        private void OnPlayerDied(PlayerDiedEvent e)
        {
            if (HasEffect<DeathFadeEffect>())
            {
                var fade = _effects.OfType<DeathFadeEffect>().FirstOrDefault();
                if (fade != null && !fade.IsActive)
                {
                    fade.onComplete = () => e.Player.Respawn();
                    fade.Start();
                }
            }
            else
            {
                e.Player.Respawn();
            }
        }
        public void AddEffect(IScreenEffect effect)
        {
            _effects.Add(effect);
        }

        public void StartEffect<T>() where T : IScreenEffect
        {
            foreach (var effect in _effects)
            {
                if (effect is T && !effect.IsActive)
                {
                    effect.Start();
                }
            }
        }
        public bool HasEffect<T>() where T : IScreenEffect
        {
            return _effects.Any(e => e is T);
        }

        public bool IsEffectActive<T>() where T : IScreenEffect
        {
            return _effects.Any(e => e is T && e.IsActive);
        }
        public void Update(float dt)
        {
            foreach (var effect in _effects)
            {
                if (effect.IsActive)
                    effect.Update(dt);
            }
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            foreach (var effect in _effects)
            {
                if (effect.IsActive)
                    effect.Draw(spriteBatch, graphicsDevice);
            }
        }
    }
}



