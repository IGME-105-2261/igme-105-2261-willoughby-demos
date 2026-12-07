using System;
using System.Collections.Generic;
using System.Text;

namespace Exam4Review
{
    internal abstract class Character
    {
        protected int x;
        protected int y;
        protected string name;

        public Character(int x, int y, string name)
        {
            this.x = x;
            this.y = y;
            this.name = name;
        }

        public abstract void Attack(); //Abstract Method
    }
}
