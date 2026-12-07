using System;
using System.Collections.Generic;
using System.Text;

namespace Exam4Review
{
    internal class Enemy : Character
    {
        private int health;

        public Enemy(int x, int y, string name, int health)
            : base(x, y, name)
        {
            this.health = health;
        }

        public override void Attack()
        {
            Console.WriteLine($"{name} attacks with it's claws!");
        }
    }
}
