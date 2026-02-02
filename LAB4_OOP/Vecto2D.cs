using System;

namespace Lab04_Abstract
{
    public class Vector2D : AVecto
    {
        private float _x;
        private float _y;

        public Vector2D(float x, float y)
        {
            this._x = x;
            this._y = y;
        }

        public float X { get { return _x; } }
        public float Y { get { return _y; } }

        public override void ShowInfo()
        {
            Console.WriteLine($"Vector2D({_x}, {_y})");
        }

        public override float Modulus()
        {
            return (float)Math.Sqrt(_x * _x + _y * _y);
        }

        public override AVecto Add(AVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return new Vector2D(this._x + v._x, this._y + v._y);
            }
            return null; 
        }

        public override AVecto Subtract(AVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return new Vector2D(this._x - v._x, this._y - v._y);
            }
            return null;
        }

        public override float DotProduct(AVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return (this._x * v._x) + (this._y * v._y);
            }
            return 0;
        }
    }
}