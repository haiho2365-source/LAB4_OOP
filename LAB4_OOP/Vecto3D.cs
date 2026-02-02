using System;

namespace Lab04_Abstract
{
    public class Vector3D : AVecto
    {
        private float _x, _y, _z;

        public Vector3D(float x, float y, float z)
        {
            this._x = x;
            this._y = y;
            this._z = z;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Vector3D({_x}, {_y}, {_z})");
        }

        public override float Modulus()
        {
            return (float)Math.Sqrt(_x * _x + _y * _y + _z * _z);
        }

        public override AVecto Add(AVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return new Vector3D(this._x + v._x, this._y + v._y, this._z + v._z);
            }
            return null;
        }

        public override AVecto Subtract(AVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return new Vector3D(this._x - v._x, this._y - v._y, this._z - v._z);
            }
            return null;
        }

        public override float DotProduct(AVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return (this._x * v._x) + (this._y * v._y) + (this._z * v._z);
            }
            return 0;
        }
    }
}