using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public abstract class Entity: Block
    {
        
        public Entity(Stack<Block>[,] grid) : base(grid)
        {

        }       
    }
}
