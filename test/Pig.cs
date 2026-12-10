using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace test
{
   public class Pig: Animal
    {
        public Pig(Stack<Block>[,] grid): base(grid)
        {
        }
       

    }
}
