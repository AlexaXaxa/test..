using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Animal : Entity
    {
        public Animal(Stack<Block>[,] grid) : base(grid)
        {
        }

        public void MoveChance(Animal animal)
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
                        MoveTo(animal, Y, X - 1);
                    }
                    else //pos
                    {
                        MoveTo(animal, Y, X + 1);
                    }
                }
                else //y
                {
                    //neg
                    if (rnd_pos_neg == 0)
                    {
                        MoveTo(animal, Y - 1, X);
                    }
                    else // pos
                    {
                        MoveTo(animal, Y + 1, X);
                    }
                }
            }
        }
    }
}
