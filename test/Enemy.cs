using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Enemy:Entity
    {
        public event Action? Damage;
        delegate (int, int) PlayerCoords();
        public Enemy(Stack<Block>[,] grid) : base(grid)
        {

        }
        public void MoveChance(Enemy enemy)
        {

            Random rnd = new();
            int random_num = rnd.Next(1, 51);

            bool playerFound = false;

            PlayerCoords PlayerCoords = delegate ()
            {
                for (int y = enemy.Y - 5; y < enemy.Y + 5; y++)
                {
                    for (int x = enemy.X - 5; x < enemy.X + 5; x++)
                    {
                        if (y > -1 && x > -1&& y<Grid.GetLength(0)-1 &&x<Grid.GetLength(1)-1)
                        {
                            if (Grid[y, x].Peek() is Player)
                            {
                                playerFound = true;
                                return (y, x); //i must return heros coord here
                            }
                            else
                            {
                                playerFound = false;
                            }
                        }

                    }
                }
                return (0, 0);
            };

            if (random_num == 1)
            {
                (int, int) playerCoords = PlayerCoords.Invoke();

                if (playerFound == true)
                {
                    Console.WriteLine("I found him!");
                    Hunting(enemy, playerCoords);
                }
                else
                {
                    enemy.FreeRoaming(enemy);
                }

            }
            
        }

        public void Hunting(Enemy enemy, (int, int) coords)
        {
            int PlayerY = coords.Item1;
            int PlayerX = coords.Item2;


            if(Math.Abs((PlayerY-enemy.Y))<2 && Math.Abs((PlayerX - enemy.X)) < 2)
            {
                Damage?.Invoke();
            }


            if (PlayerY < enemy.Y)
            {
                enemy.MoveTo(enemy, enemy.Y - 1, enemy.X);
                return;
            }
            else if (PlayerY > enemy.Y)
            {
                enemy.MoveTo(enemy, enemy.Y + 1, enemy.X);
                return;
            }
            else if(PlayerX < enemy.X)
            {
                enemy.MoveTo(enemy, enemy.Y, enemy.X - 1);
                return;
            }
            else if(PlayerX> enemy.X)
            {
                enemy.MoveTo(enemy, enemy.Y, enemy.X + 1);
                return;
            }
        }
    }
}
