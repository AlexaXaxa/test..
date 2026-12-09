using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Zombie: Entity
    {
        public Zombie(int y, int x, Stack<Block>[,] grid) :base (grid)
        {

        }
    }
}
