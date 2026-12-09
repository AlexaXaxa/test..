using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Plank: NotAnEntity
    {
        public Plank(Stack<Block>[,] grid) : base(grid)
        {

        }
    }
}
