using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Water: NotAnEntity
    {
        public Water(Stack<Block>[,] grid): base(grid) { }
    }
}
