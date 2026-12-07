using System;
using System.Collections.Generic;
using System.Text;

namespace Exam4Review
{
    internal class Player : Character
    {
        private int experience;

        public Player (string name)
            : base (0, 0, name)
        {
            experience = 0;
        }

        public override void Attack()
        {
            Console.WriteLine($"{name} swings their sword!");
        }

        public void Print()
        {
            Console.WriteLine($"{name} is at position " +
                $"({x}, {y}) and has {experience} xp.");
        }
    }
}
