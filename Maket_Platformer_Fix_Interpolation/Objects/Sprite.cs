using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;


namespace Maket_Platformer_Fix_Interpolation
{
    public class Sprite
    {
        public Texture2D Texture;
        public Rectangle Rect;
        public Rectangle Srect;

        public Vector2 Velocity;



        public Sprite(Texture2D texture, Rectangle rect, Rectangle srect)
        {
            Texture = texture;
            Rect = rect;
            Srect = srect;
            Velocity = new();
        }
        public virtual void Update(KeyboardState keystate, float dt) { }
        public virtual void Update(GameTime gameTime) { }
        public virtual void Update(float dt) { }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Rect, Srect, Color.White);
        }
    }
}


