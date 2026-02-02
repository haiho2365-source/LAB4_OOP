using System;

namespace Lab04_Abstract
{
    public abstract class AVecto
    {
        public abstract void ShowInfo();

        public abstract AVecto Add(AVecto other);
        public abstract AVecto Subtract(AVecto other);

        public abstract float DotProduct(AVecto other);
        public abstract float Modulus();
    }
}