using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace test
{
    public partial class Menu : Form
    {
        public event Action Closed;
        public event Action MusicOnOff;
        public Menu()
        {
            InitializeComponent();

        }

        public void CreateEverything()
        {
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            BackColor = Color.DarkRed;


            Button musicbutton = new Button();
            this.Controls.Add(musicbutton);
            musicbutton.Text = "Music On/Off";
            musicbutton.Parent = this;
            int width = musicbutton.Parent.Width / 4;
            int height = musicbutton.Parent.Height / 5;
            musicbutton.Size = new Size(width, height);

            musicbutton.Location = new Point((musicbutton.Parent.Width / 2) - ((width) / 2), (musicbutton.Parent.Height / 2) - ((height) / 2));
            musicbutton.Click += Musicbutton_Click;
            musicbutton.FlatStyle = FlatStyle.Flat;
            musicbutton.FlatAppearance.BorderColor = Color.Black;
            musicbutton.FlatAppearance.BorderSize = 1;


            Button exitbutton = new Button();

            exitbutton.Text = "Resume";
            exitbutton.Parent = this;
            int Ewidth = exitbutton.Parent.Width/7;
            int Eheight = exitbutton.Parent.Height / 8;
            exitbutton.Size = new Size(Ewidth, Eheight);
            exitbutton.Location = new Point(0, 0);
            exitbutton.FlatStyle = FlatStyle.Flat;
            exitbutton.FlatAppearance.BorderColor = Color.Black;
            exitbutton.FlatAppearance.BorderSize = 1;

            this.Controls.Add(exitbutton);
            exitbutton.Click += Exitbutton_Click;

        }
        private void Musicbutton_Click(object? sender, EventArgs e)
        {

            MusicOnOff?.Invoke();

        }

        private void Exitbutton_Click(object? sender, EventArgs e)
        {
            Closed?.Invoke();
            this.Hide();
        }

        // Source - https://stackoverflow.com/a/59478243
        // Posted by jd0x0021, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-12-05, License - CC BY-SA 4.0

        protected override void OnPaint(PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, Color.Black, ButtonBorderStyle.Solid);
        }

    }
}
