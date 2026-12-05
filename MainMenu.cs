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
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
          
            button1.PerformClick();
        }

      
        private void LoadUserControl(UserControl uc)
        {
            panel1.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Add(uc);
            uc.BringToFront();
        }

        private void warnaButton(Button activeBtn)
        {
            button1.BackColor = Color.LightGray;
            button2.BackColor = Color.LightGray;
            button3.BackColor = Color.LightGray;
            activeBtn.BackColor = Color.Blue;
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            warnaButton(button1);
            mejaUC uc = new mejaUC();
            LoadUserControl(uc);
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            warnaButton(button2);
            MenuUC uc = new MenuUC();
            LoadUserControl(uc);
        }

     
        private void button3_Click(object sender, EventArgs e)
        {
            warnaButton(button3);
            HistroyUc uc = new HistroyUc();
            LoadUserControl(uc);
        }
    }
}