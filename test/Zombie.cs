using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Zombie: Enemy
    {
        public Zombie(Stack<Block>[,] grid) :base (grid)
        {

        }
    }
}
