using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace test
{
   public class Pig
    {
        public int Y { get; set; }
        public int X { get; set; }
        public Stack<Blocks>[,] Grid;

        public Pig(int y, int x, Stack<Blocks>[,] grid)
        {
            Y = y;
            X = x;

            Grid = grid;
            InitializingPosition(Y, X);
        }
        public void InitializingPosition(int y, int x)
        {
            Grid[y, x].Push(Blocks.Pig);
        }
        public void MoveChance()
        {
            Random rnd = new();
            
            int random_num = rnd.Next(1, 51);
            int random_xy = rnd.Next(0, 2);
            int rnd_pos_neg = rnd.Next(0, 2);
            if(random_num == 1)
            {
                //x
                if(random_xy == 0)
                {
                    //neg
                    if(rnd_pos_neg == 0)
                    {
                        
                        Grid[Y, X].Pop();
                        Y = Y;
                        X = X-1;
                        Grid[Y, X].Push(Blocks.Pig);
                    }
                    else //pos
                    {
                        Grid[Y, X].Pop();
                        Y = Y;
                        X = X + 1;
                        Grid[Y, X].Push(Blocks.Pig);
                    }
                }
                else //y
                {
                    //neg
                    if (rnd_pos_neg == 0)
                    {
                        Grid[Y, X].Pop();
                        Y = Y-1;
                        X = X ;
                        Grid[Y, X].Push(Blocks.Pig);
                    }
                    else // pos
                    {
                        Grid[Y, X].Pop();
                        Y = Y + 1;
                        X = X;
                        Grid[Y, X].Push(Blocks.Pig);
                    }
                }
            }
        }

    }
}
