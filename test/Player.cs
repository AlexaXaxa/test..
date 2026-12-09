using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace test
{
    public class Player: Entity
    {
        public int X { get; set; }
        public int Y { get; set; }
        public override Stack<Blocks>[,] Grid { get; }
        public override Blocks Type { get { return Blocks.Player; } }

        public Player(int y, int x, Stack<Blocks>[,] grid)
        {
            Y = y;
            X = x;
            Grid = grid;
            InitializingPosition(Y, X);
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
        public void MoveTo(int newHeroY, int newHeroX)
        {

            int hight = Grid.GetLength(0); //12 клеток amountOfGridRows
            int wide = Grid.GetLength(1); //16 клеток amountOfGridColumns

            if (newHeroX > wide - 1)
            {
                newHeroX = X;
            }
            if (newHeroY > hight - 1)
            {
                newHeroY = Y;
            }
            if (newHeroX < 0)
            {
                newHeroX = 0;
            }
            if (newHeroY < 0)
            {
                newHeroY = 0;
            }

            //grid[newHeroY, newHeroX].Peek() must be an object
            //grid[newHeroY, newHeroX].Peek() is NotAnEntity
            //   &&
            // && (grid[newHeroY, newHeroX].Count() - player.GroundCount() < 2)
            if ( Grid[newHeroY, newHeroX].Peek() != Blocks.Void
               && Grid[newHeroY, newHeroX].Peek() != Blocks.Water
               )
            {
                Grid[Y, X].Pop();
                Y = newHeroY;
                X = newHeroX;
                Grid[Y, X].Push(Type);
            }


        }
    }
}
