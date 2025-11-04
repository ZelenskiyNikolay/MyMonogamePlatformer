using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata;

namespace Maket_Platformer_Fix_Interpolation
{
    public class Animator
    {
        public List<Animation> Animations;
        private bool rotation = false;
        public bool Rotation { get { return rotation; } set { rotation = value; } }
        public Animator() 
        {
            Animations = new List<Animation>();
        }
        public void LoadAnimation(List<Rectangle> AnimationRactangleList, Texture2D texture2D)
        {
            Animations.Add(new Animation(AnimationRactangleList, texture2D));
        }
        public void Update(Animation anim)
        {
            if (anim.TempSpeedAnim > 1)
            {
                anim.TempSpeedAnim--;
            }
            else
            {
                anim.FrameAnim = (anim.FrameAnim + 1) % anim.ColFremes;
                anim.TempSpeedAnim = 101 - anim.AnimSpeed;
            }
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 prevPos, Vector2 currPos,
                 Rectangle size, bool flip,bool attack, float alpha, Animation anim)
        {
            Vector2 interpolatedPosition = Vector2.Lerp(prevPos, currPos, alpha);
            Rectangle destRect = new Rectangle(
                (int)interpolatedPosition.X, (int)interpolatedPosition.Y,
                size.Width, size.Height);

            if (attack)
            {
                destRect.X = destRect.X - 14; destRect.Width = destRect.Width + 29;
            }

            var effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(anim.Texture, destRect, anim.AnimRectSrc[anim.FrameAnim], Color.White, 0, Vector2.Zero, effects, 0);
        
        }
    
    }
}


