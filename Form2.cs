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
    public partial class Form2 : Form
    {
        private HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();
        public Form2()
        {
            InitializeComponent();
        }
        private void RenderButton()
        {
            foreach (var item in panel1.Controls)
            {
                if (item is Button button)
                {
                    button.Click += Button_Click;
                }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            //foreach(var item in panel1.Controls)
            //{
            //    var Table =db.RestaurantTables.FirstOrDefault(x=>x.)
            //}
        }

        private void Button_Click(object sender, EventArgs e)
        {
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
