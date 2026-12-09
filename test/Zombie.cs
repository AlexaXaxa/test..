using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Zombie: Entity
    {
        public int X { get; set; }
        public int Y { get; set; }
        public override Stack<Blocks>[,] Grid { get; }
        public override Blocks Type { get { return Blocks.Zombie; } }

        public Zombie(int y, int x, Stack<Blocks>[,] grid)
        {
            Y = y;
            X = x;
            Grid = grid;
            InitializingPosition(Y, X);
        }
    }
}
