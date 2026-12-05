using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HovSedhep
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            button1.PerformClick();
        }

         private void addUserControl(UserControl uc)
        {
            panel1.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Add(uc);
            uc.BringToFront();
        }

        
        void warnaButton(int indexWarna)
        {
            
            button1.BackColor = Color.LightGray;
            button2.BackColor = Color.LightGray;
            button3.BackColor = Color.LightGray;

            
            if (indexWarna == 1) button1.BackColor = Color.Blue;
            else if (indexWarna == 2) button2.BackColor = Color.Blue;
            else if (indexWarna == 3) button3.BackColor = Color.Blue;
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            warnaButton(1);
            mejaUC uc = new mejaUC(); 
            addUserControl(uc);
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            warnaButton(2);
            MenuUC uc = new MenuUC(); 
            addUserControl(uc);
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            warnaButton(3);
            HistroyUc uc = new HistroyUc(); 
            addUserControl(uc);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}   