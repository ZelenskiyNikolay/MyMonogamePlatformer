using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Maket_Platformer_Fix_Interpolation
{
    using Microsoft.Xna.Framework;
    using Microsoft.Xna.Framework.Graphics;
    using System;

    public class DeathFadeEffect : IScreenEffect
    {
        private readonly Texture2D blankTexture;
        public Action onComplete;
        private float fade = 0f;
        private bool isFadingOut = true;
        private float speed = 1f;

        public bool IsActive { get; private set; }

        public DeathFadeEffect(GraphicsDevice graphicsDevice, Action onComplete = null)
        {
            blankTexture = new Texture2D(graphicsDevice, 1, 1);
            blankTexture.SetData(new[] { Color.White });
            this.onComplete = onComplete;
        }

        public void Start()
        {
            IsActive = true;
            fade = 0f;
            isFadingOut = true;
        }

        public void Update(float dt)
        {
            if (!IsActive) return;

            if (isFadingOut)
            {
                fade += dt * speed;
                if (fade >= 1f)
                {
                    fade = 1f;
                    isFadingOut = false;
                    onComplete?.Invoke();
                }
            }
            else
            {
                fade -= dt * speed;
                if (fade <= 0f)
                {
                    fade = 0f;
                    IsActive = false;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            var vp = graphicsDevice.Viewport;

            spriteBatch.Draw(
                blankTexture,
                new Rectangle(0, 0, vp.Width, vp.Height),
                new Color(255, 0, 0) * fade
            );
        }
    }

}


