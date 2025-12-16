/*
 * Greeting Card
 * 15.12.25
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreetingCard
{
    public partial class Form1 : Form
    {
        //Global Variables
        //For drawing objects
        SolidBrush whiteBrush = new SolidBrush(Color.White);
        SolidBrush greenBrush = new SolidBrush(Color.MediumSeaGreen);
        SolidBrush redBrush = new SolidBrush(Color.MediumVioletRed);
        SolidBrush yellowBrush = new SolidBrush(Color.Yellow);
        SolidBrush lightRedBrush = new SolidBrush(Color.PaleVioletRed);
        Font drawFont = new Font("Vivaldi", 22, FontStyle.Bold);

        //For Animation
        int width = 100;
        int stepSize = 20;
        int textX = 68;
        int textY = 9;
        int y4 = 150;
        int y5 = 170;
        int y6 = 180;
        int xS = 40;
        int yS = 400;
        
        Boolean textDirection = true;
        Boolean clearScreen = false;
        Boolean stopAnimation = false;



        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            //Graphics before Click
            if (clearScreen == false)
            {
                g.Clear(Color.Gold);
                g.DrawString("Happy Easter", drawFont, redBrush, 68, 9);
                g.FillEllipse(whiteBrush, 100, 100, 100, 150);
                g.FillRectangle(greenBrush, 100, 175, 100, 10);
                g.FillRectangle(lightRedBrush, 102, 190, 98, 10);
                g.FillEllipse(yellowBrush, 225, y4, 20, 28);
                g.FillEllipse(greenBrush, 210, y5, 25, 30);
                g.FillEllipse(lightRedBrush, 230, y6, 30, 37);
            }
            //Graphics after Click
            else if (clearScreen == true)
            {
                g.Clear(Color.LawnGreen);
                g.FillEllipse(yellowBrush, 225, y4, 20, 28);
                g.FillEllipse(greenBrush, 210, y5, 25, 30);
                g.FillEllipse(lightRedBrush, 230, y6, 30, 37);
                g.FillEllipse(whiteBrush, 100, 100, width, 150);
                g.FillRectangle(lightRedBrush, 102, 190, 98, 10);
                g.FillRectangle(greenBrush, 100, 175, 100, 10);
                g.DrawString("Happy Easter", drawFont, whiteBrush, textX, textY);
                g.FillEllipse(lightRedBrush, xS, yS, 60, 90);
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            //set Boolean to false, so the screen refreshes
            clearScreen = true;
            //starts the animation
            animationTimer.Enabled = true;
            this.Refresh();
        }

        private void animationTimer_Tick(object sender, EventArgs e)
        {
            //start the Animation
            ballMovement();
            //when to stop the Animation
            if (yS > -420)
            {
                stopAnimation = true;
                Invalidate();
            }
        }

        private void ballMovement()
        {
            int count2 = 0;
            while (count2 < 1)
            {
                if (textDirection)
                    textX = textX + stepSize;
                else textX = textX - stepSize;
                if (textX > ClientSize.Width - width || textX < 0)
                    textDirection = !textDirection;
                count2 += 1;
            }
            for (int i = 0; i < 1; i++)
            {
                y4 = y4 - stepSize;
                y5 = y5 + stepSize;
                y6 = y6 + stepSize;
            }
            for (int i = 0; i < 1; i++)
            {
                yS = yS - stepSize;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void blinkTimer_Tick(object sender, EventArgs e)
        {

        }
    }
}
