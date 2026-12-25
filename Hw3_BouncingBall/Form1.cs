using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hw3_BouncingBall
{
    public partial class Form1 : Form
    {
        int ballSize = 30 ;
        float ballY = 50, ballX = 50;
        float dx = 4, dy = 4;
        public Form1()
        {
            DoubleBuffered = true;
            InitializeComponent();
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            trackSpeed.Scroll += trackSpeed_Scroll;
            timer1.Tick += timer1_Tick;
            timer1.Interval = 20;
        }
        private void trackSpeed_Scroll(object sender, EventArgs e)
        {
            int speed = trackSpeed.Value;
            dx = dx >= 0 ? speed : -speed;
            dy = dy >= 0 ? speed : -speed;
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            ballX += dx;
            ballY += dy;
            if (ballX <= 0 || ballX + ballSize >= ClientSize.Width)
            {
                dx = -dx; 
            }

            if (ballY <= 0 || ballY + ballSize >= ClientSize.Height)
            {
                dy = -dy; 
            }
            Invalidate();
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillEllipse(Brushes.DodgerBlue, ballX, ballY, ballSize, ballSize);
        }
    }
}
