using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace test
{
    public class Block
    {
        public Stack<Block>[,] Grid { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public Block(Stack<Block>[,] grid)
        {
            Grid = grid;
        }
        public void Initialize(Block block, int y, int x)
        {
            Y = y;
            X = x;
            Grid[y, x].Push(block);
        }
        public void MoveTo(Block block, int newy, int newx)
        {
            int hight = Grid.GetLength(0); //12 клеток amountOfGridRows
            int wide = Grid.GetLength(1); //16 клеток amountOfGridColumns

            if (newx > wide - 1)
            {
                newx = X;
            }
            if (newy > hight - 1)
            {
                newy = Y;
            }
            if (newx < 0)
            {
                newx = 0;
            }
            if (newy < 0)
            {
                newy = 0;
            }


            if (Grid[newy, newx].Peek() is not (Void or Water or Entity))
            {
                Grid[block.Y, block.X].Pop();
                block.Y = newy;
                block.X = newx;
                Grid[block.Y, block.X].Push(block);
            }

        }
    }
}
