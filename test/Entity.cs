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
        public void FreeRoaming(Entity entity)
        {
            Random rnd = new();
            
          
            int random_xy = rnd.Next(0, 2);
            int rnd_pos_neg = rnd.Next(0, 2);

            //x
            if (random_xy == 0)
            {
                //neg
                if (rnd_pos_neg == 0)
                {
                    MoveTo(entity, Y, X - 1);
                }
                else //pos
                {
                    MoveTo(entity, Y, X + 1);
                }
            }
            else //y
            {
                //neg
                if (rnd_pos_neg == 0)
                {
                    MoveTo(entity, Y - 1, X);
                }
                else // pos
                {
                    MoveTo(entity, Y + 1, X);
                }
            }
        }
       
    }
}
