using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace test
{
    public class Player: Entity
    {
        public Player(Stack<Block>[,] grid): base(grid)
        {

        }

        /// <summary>
        /// Count -1 (- players head)
        /// </summary>
        /// <returns></returns>
        public int GroundCount()
        {
            return Grid[Y, X].Count -1; 
        }
        /// <summary>
        /// - players head and - void block
        /// </summary>
        /// <returns></returns>
        public int Z()
        {
            return Grid[Y, X].Count -2;
        }
        
        public int Count()
        {
            return Grid[Y, X].Count;
        }

   
    }
}
