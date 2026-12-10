using System.Media;
using System.Runtime.InteropServices;
using System.Text;

namespace test
{
    public partial class Form1 : Form
    {
        #region vars
        private Bitmap frameBuffer = new Bitmap(bitmapWidth, bitmapHeight);
        private bool IsSharp = false;
        static int bitmapWidth = 320;
        static int bitmapHeight = 240;
        static int tilesize = 16;
        static int amountOfGridColumns = bitmapWidth/tilesize;
        static int amountOfGridRows = bitmapHeight/tilesize;

        //grid has amountOfGridColumns elements (arrays) and each of them have amountOfGridRows 
        // rows = number of arrays
        // columns = number of elements in a array
        // Every cell in a grid is a stack och Blocks
        Stack<Block>[,] grid = new Stack<Block>[amountOfGridRows, amountOfGridColumns];
        //Stack<Blocks>[,] grid = new Stack<Blocks>[amountOfGridRows, amountOfGridColumns];
        List<Animal> AnimalList = new();
        List<Enemy> EnemyList = new();

        private int setHeroX = 0;
        private int setHeroY = 0;
        Player player;

        static int[] inventory = new int[3];
        static int selectedSlot = 1;

        Label coordsHero;
        Label coordsMouse;


        SoundPlayer sound_player;
        bool closed = false;
        bool playing = true;
        

        #endregion
        public Form1()
        {
           
            InitializeComponent();

            Size = new Size(800, 600);
            DoubleBuffered = true;

            GridInitializer();
            WorldGeneration();
            CreateAnInventory();

            KeyDown += Form1_KeyDown;
            MouseDown += Form1_MouseDown;
            MouseWheel += Form1_MouseWheel;
            MouseMove += Form1_MouseMove;
           
            
            coordsHero = new();
            coordsMouse = new();
            coordsHero.AutoSize = true;
            coordsMouse.AutoSize = true;
            coordsMouse.Dock =DockStyle.Right;
            Controls.Add(coordsHero);
            Controls.Add(coordsMouse);


            System.Windows.Forms.Timer timer = new();
            timer.Interval = 16;
            timer.Tick += Timer_Tick;
            timer.Start();

            InitializeSound();

          
        }


        private void InitializeSound()
        {
            // Create an instance of the SoundPlayer class.
            sound_player = new SoundPlayer();
            
            sound_player.SoundLocation = "sound.wav";
            sound_player.PlayLooping();
        }

        private void GridInitializer()
        {
            for (int Row = 0; Row < grid.GetLength(0); Row += 1)
            {
                for (int Column = 0; Column < grid.GetLength(1); Column += 1)
                {
                    //create a stack in the grid
                    grid[Row, Column] = new Stack<Block>();
                    //create a block
                    Void voidblock = new Void(grid);
                    voidblock.Initialize(voidblock, Row, Column); //push block in the stack

                }
            }
        }
        private void WorldGeneration()
        {
            for (int i = 0; i<2; i++)
            {
                for (int Row = 0; Row < grid.GetLength(0); Row += 1)
                {
                    for (int Column = 0; Column < grid.GetLength(1); Column += 1)
                    {
                        Grass grass = new Grass(grid);
                        grass.Initialize(grass, Row, Column);

                    }
                }
            }
            
            //for (int i = 0; i < 4; i++)
            //{
            //    for (int x = 0; x < 4; x++)
            //    {
            //        grid[i, x].Pop();
            //        Water water = new Water(grid);
            //        water.Initialize(water, i, x);
            //    }
            //}

            player = new Player(grid);
            player.Initialize(player, setHeroY, setHeroX);
            
            SpawnAnimals();
            SpawnMonsters();
        }

        

        private void SpawnAnimals()
        {
            Pig pig1 = new(grid);
            pig1.Initialize(pig1, 5, 7);
            AnimalList.Add(pig1);

            Pig pig2 = new(grid);
            pig2.Initialize(pig2, 7, 5);
            AnimalList.Add(pig2);

            Pig pig3 = new(grid);
            pig3.Initialize(pig3, 5, 10);
            AnimalList.Add(pig3);

            Sheep sheep = new(grid);
            sheep.Initialize(sheep, 6, 7);
            AnimalList.Add(sheep);

        }
        private void SpawnMonsters()
        {
            Zombie zombie = new(grid);
            zombie.Initialize(zombie, 10, 10);
            zombie.Damage += Zombie_Damage;
            EnemyList.Add(zombie);
        }

        private void Zombie_Damage()
        {
            if (player.alive)
            {
                player.TakeDamage(Blocks.Zombie);
            }


        }

        private void CreateAnInventory()
        {
            inventory[0] = 1; //tool
            inventory[1] = 2; //block
            inventory[2] = 3; //empty
        }



        /// <summary>
        /// coords display method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseMove(object? sender, MouseEventArgs e)
        {
            float scaleX = (float)bitmapWidth / ClientSize.Width;
            float scaleY = (float)bitmapHeight / ClientSize.Height;

            int bitmapMouseX = (int)(e.X * scaleX);
            int bitmapMouseY = (int)(e.Y * scaleY);

            int tileX = bitmapMouseX / tilesize;
            int tileY = bitmapMouseY / tilesize;
            Stack<Block> cell = grid[tileY, tileX];
            int Zmouse = cell.Count - 1;

            coordsMouse.Text = String.Format("Mouse Z - level: {0}", Zmouse.ToString());
        }
        /// <summary>
        /// Inventory method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseWheel(object? sender, MouseEventArgs e)
        {
            int notches = e.Delta / 120;
            selectedSlot = selectedSlot + notches;

            if (selectedSlot < 0)
            {
                while (selectedSlot < -(inventory.Length))
                {
                    selectedSlot = selectedSlot + inventory.Length;
                }
                selectedSlot = inventory.Length + selectedSlot;
            }
            else
            {
                while (selectedSlot > inventory.Length - 1)
                {
                    selectedSlot = selectedSlot - inventory.Length;
                }
            }


        }
        /// <summary>
        /// Building method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            float scaleX = (float) bitmapWidth / ClientSize.Width;
            float scaleY = (float) bitmapHeight / ClientSize.Height;

            int bitmapMouseX = (int)(e.X * scaleX);
            int bitmapMouseY = (int)(e.Location.Y * scaleY);

            int tileX = bitmapMouseX / tilesize;
            int tileY = bitmapMouseY / tilesize;


            int distanseX = Math.Abs(player.X - tileX);
            int distanseY = Math.Abs(player.Y - tileY);

            int currentItem = inventory[selectedSlot];

            //if not equal to 
            if
                (distanseX <= 2 && distanseY <= 2 
                && 
                    (grid[tileY, tileX].Peek() is not Water 
                     && grid[tileY, tileX].Peek() is not Entity
                    )
                )
            {
                // кирка
                if(currentItem== 1)
                {  
                    if(grid[tileY, tileX].Count > 1)
                    {
                        grid[tileY, tileX].Pop();
                    }                      
                }
                else if(currentItem == 2)
                {
                    Plank plank = new Plank(grid);
                    grid[tileY, tileX].Push(plank); //planks
                }
                else if (currentItem == 3)
                {
                    Grass grass = new Grass(grid);
                    grid[tileY, tileX].Push(grass); //grass
                }

            }

        }

        /// <summary>
        /// Walking/hotkeys method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                Menu menu = new Menu();
                menu.Owner = this;
                menu.StartPosition = FormStartPosition.CenterParent;
                menu.Size = new Size(menu.Owner.Width / 2, menu.Owner.Height / 2);
                menu.CreateEverything();
                menu.Closed += () => closed = true;

                menu.MusicOnOff += () => {
                    if (playing)
                    {
                        sound_player.Stop();
                        playing = false;
                    }
                    else
                    {
                        sound_player.PlayLooping();
                        playing = true;
                    }
                    
                
                };
                menu.ShowDialog();

            }
            
            #region HotKeys
            if (e.Control && e.KeyCode == Keys.D)
            {
                DoubleBuffered = !DoubleBuffered;
                return;
            }
            else if(e.Control && e.KeyCode == Keys.S)
            {
                IsSharp = !IsSharp;
                return;
            }

            if (e.KeyCode == Keys.D1) selectedSlot = 0;
            if (e.KeyCode == Keys.D2) selectedSlot = 1;
            if (e.KeyCode == Keys.D3) selectedSlot = 2;

            #endregion

            #region HeroMovement

            int newHeroX = player.X;
            int newHeroY = player.Y;

            switch (e.KeyCode)
            {
                case (Keys.W):
                    newHeroY--;
                    break;
                case (Keys.D):
                    newHeroX++;
                    break;
                case (Keys.S):
                    newHeroY++;
                    break;
                case (Keys.A):
                    newHeroX--;
                    break;

            }

            player.MoveTo(player, newHeroY, newHeroX);
            
            #endregion
        }




        #region Rendering
        /// <summary>
        /// Rendering method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer_Tick(object? sender, EventArgs e)
        {

            foreach (Animal animal in AnimalList)
            {
                animal.MoveChance(animal);
            }
            foreach (Enemy enemy in EnemyList)
            {
                enemy.MoveChance(enemy);
            }

            using (Graphics g = Graphics.FromImage(frameBuffer))
            {
                g.Clear(Color.Black);
                Brush color; 
                
                for (int x = 0; x< amountOfGridColumns; x++)
                {
                    for (int y = 0; y< amountOfGridRows; y++)
                    {
                        int columnPixelCoords = x * tilesize;
                        int RowPixelCoords = y * tilesize;

                        

                        switch (grid[y, x].Peek())
                        {
                           
                            case (Water):
                                color = Brushes.Blue;
                                break;
                           
                            case (Player):
                                color = Brushes.Red;
                                break;
                            
                            case (Void):
                                color = Brushes.Black;
                                break;
                           
                            case (Plank):
                                color = Brushes.Brown;
                                break;

                            case (Pig):
                                color = Brushes.Pink;
                                break;
                            case (Zombie):
                                color = Brushes.DarkGreen;
                                break;
                            case (Sheep):
                                color = Brushes.White;
                                break;
                            default:
                                //grass
                                color = Brushes.LimeGreen;
                                break;
                        }

                        g.FillRectangle(color, columnPixelCoords, RowPixelCoords, tilesize - 1, tilesize - 1);
                        DeepnessFilter(g,y, x, columnPixelCoords, RowPixelCoords, tilesize - 1, tilesize - 1);
                    }
                }

                #region inventory
                int slotSize = 22;
                int startX = (bitmapWidth - (3 * slotSize)) / 2;
                int startY = bitmapHeight - slotSize - 5;
                
                for (int i = 0; i < 3; i++)
                {
                    int x = startX + (i * slotSize);
                    g.FillRectangle(Brushes.DarkGray, x, y: startY, slotSize-2, slotSize-2);

                    if(i == selectedSlot)
                    {
                        g.DrawRectangle(Pens.Yellow, x, startY, slotSize -2, slotSize -2);
                    }
                    else
                    {
                        g.DrawRectangle(Pens.Black, x, startY, slotSize - 2, slotSize - 2);
                    }

                    int itemId = inventory[i];
                    if(itemId == 1)
                    {
                        g.FillRectangle(Brushes.Black, x + 4, startY + 4, slotSize-2-7, slotSize-2-7);
                    }
                    else if (itemId == 2) 
                    {
                        g.FillRectangle(Brushes.Yellow, x + 4, startY + 4, slotSize - 2 - 7, slotSize - 2 - 7);
                    }
                }
                #endregion

                #region hearts
                int heartsize = bitmapWidth/32;
                startX = (bitmapWidth / 30);
                startY = bitmapHeight- (bitmapHeight/ 15);

                int Hp = player.CurrentHp;
                int Damage = player.FullHp - player.CurrentHp;

                int state = 0;
                for (int i = 0; i < Hp; i++)
                {
                    int x = startX + (i * heartsize);
                    //start x, start y, width, height
                    g.FillRectangle(Brushes.Red, x, startY, heartsize - (heartsize/5), heartsize - (heartsize / 5));
                    g.DrawRectangle(Pens.Black, x, startY, heartsize - (heartsize / 5), heartsize - (heartsize / 5));
                    state = x;
                }
                state = state + heartsize;
                for (int i = 0; i < Damage; i++)
                {
                    int x = state + (i * heartsize);
                    //start x, start y, width, height
                    g.FillRectangle(Brushes.Gray, x, startY, heartsize - (heartsize / 5), heartsize - (heartsize / 5));
                    g.DrawRectangle(Pens.Black, x, startY, heartsize - (heartsize / 5), heartsize - (heartsize / 5));
                }

                #endregion
                DisplayCoords();
            }

            Invalidate();
        }
        private void DeepnessFilter(Graphics g, int y, int x, int columnPixelCoords, int RowPixelCoords, int ts, int ts2)
        {
            using (SolidBrush black = new SolidBrush(Color.Black))
            using(SolidBrush white = new SolidBrush(Color.White))
            {
                if (grid[y, x].Count < player.Count())
                {
                    int difference = player.Count() - grid[y, x].Count;
                    int alpha = difference * 50;
                    black.Color = Color.FromArgb(alpha, 0, 0, 0);

                    g.FillRectangle(black, columnPixelCoords, RowPixelCoords, ts, ts2);

                }
                else if (grid[y, x].Count > player.Count())
                {
                    int difference = grid[y, x].Count - player.Count();
                    int alpha = difference * 50;
                    white.Color = Color.FromArgb(alpha, 255, 255, 255);

                    g.FillRectangle(white, columnPixelCoords, RowPixelCoords, ts, ts2);
                }
            }
        }
        private void DisplayCoords()
        {
            int Zhero = player.Z();
            string s = "Hero Z-level: " + Zhero.ToString();
            coordsHero.Text = s;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (IsSharp)
            {
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

                e.Graphics.DrawImage(frameBuffer, 0, 0, ClientSize.Width, ClientSize.Height);
            }
            else
            {
                e.Graphics.DrawImage(frameBuffer, 0, 0, ClientSize.Width, ClientSize.Height);
            }

        }
        #endregion 
    }
}
