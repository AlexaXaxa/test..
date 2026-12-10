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

            if (random_num == 1)
            {
                animal.FreeRoaming(animal);

            }
                

        }
    }
}
