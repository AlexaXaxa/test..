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
        /// <summary>
        /// Count -1 (- players head). How many blocks are underneath the block. Including void block
        /// </summary>
        /// <returns></returns>
       
    }
}
