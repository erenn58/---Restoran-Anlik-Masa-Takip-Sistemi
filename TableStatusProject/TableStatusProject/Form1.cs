using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TableStatusProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TableStatusDEntities context = new TableStatusDEntities();

            var buttons=this.Controls.OfType<Button>().ToList();
            foreach(var btn in buttons)
            {
                this.Controls.Remove(btn);
            }
            var values = context.tbltable.ToList();
            int buttonWidth = 100;
            int buttonHeight = 50;
            int padding = 10;
            int xOffSet = 10;
            int yOffSet = 10;
            for (int i = 0; i < 12; i++)
            {
                var item = values[i];
                Button button = new Button();
                button.Text = item.TableNumber.ToString();
                button.Size = new Size(buttonWidth, buttonHeight);
                button.Location = new Point(xOffSet + (i % 4) * (buttonWidth + padding), yOffSet + (i / 4) * (buttonHeight + padding));
                button.BackColor = bool.Parse(item.Status.ToString()) ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                this.Controls.Add(button);
            }
        }
    }
}
