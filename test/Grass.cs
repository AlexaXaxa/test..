using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Grass: NotAnEntity
    {
        public Grass(Stack<Block>[,] grid) : base(grid)
        {

        }
    }
}
