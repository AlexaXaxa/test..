using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace test
{
   public class Pig: Entity
    {
        public Pig(int y, int x, Stack<Block>[,] grid): base(grid)
        {
        }
        public void MoveChance(Pig pig)
        {
            Random rnd = new();

            int random_num = rnd.Next(1, 51);
            int random_xy = rnd.Next(0, 2);
            int rnd_pos_neg = rnd.Next(0, 2);
            if (random_num == 1)
            {
                //x
                if (random_xy == 0)
                {
                    //neg
                    if (rnd_pos_neg == 0)
                    {
                        MoveTo(pig, Y, X-1);
                    }
                    else //pos
                    {
                        MoveTo(pig, Y, X + 1);
                    }
                }
                else //y
                {
                    //neg
                    if (rnd_pos_neg == 0)
                    {
                        MoveTo(pig, Y-1, X);
                    }
                    else // pos
                    {
                        MoveTo(pig, Y + 1, X);
                    }
                }
            }
        }

    }
}
