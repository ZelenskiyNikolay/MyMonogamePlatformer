using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Maket_Platformer_Fix_Interpolation
{
    public class Animation
    {
        public Texture2D Texture;
        public List<Rectangle> AnimRectSrc;
        private int AnimColFremes;
        private int frameAnim = 0;
        private int animSpeed = 95;//�������� ��������
        private int tempSpeedAnim = 0;
        public int ColFremes { get { return AnimColFremes; } set { AnimColFremes = value; } }
        public int TempSpeedAnim { get { return tempSpeedAnim; } set { tempSpeedAnim = value; } }
        public int AnimSpeed { get { return animSpeed; } set { animSpeed = value; } }
        public int FrameAnim { get { return frameAnim; } set { frameAnim = value; } }
        public Animation(List<Rectangle> AnimationRactangleList, Texture2D texture2D) 
        {
            AnimRectSrc = AnimationRactangleList;
            Texture = texture2D;
            ColFremes = AnimationRactangleList.Count;
        }
    }
}


