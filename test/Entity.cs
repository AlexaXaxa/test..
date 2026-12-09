using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public abstract class Entity
    {
        public abstract Stack<Blocks>[,] Grid { get; }
        public abstract Blocks Type { get;  }



        public void InitializingPosition(int y, int x)
        {
            Grid[y, x].Push(Type);
        }





        public bool BoundariesCheck()
        {
            return true;
        }

        public void MoveTo(int testy, int testx)
        {

        }
    }
}
