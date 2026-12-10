using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace test
{
    public class Player: Entity
    {

        public int FullHp = 10;
        public int CurrentHp = 10;
        public bool alive = true;
        public Player(Stack<Block>[,] grid): base(grid)
        {
            
        }
        public void TakeDamage(Blocks entity)
        {

            if(entity == Blocks.Zombie)
            {
                if (CurrentHp - 3 > 0)
                {
                    CurrentHp = CurrentHp - 3;
                }
                else
                {
                    CurrentHp = 0;
                    //die
                   
                }
                
            }
        }
   
    }
}
