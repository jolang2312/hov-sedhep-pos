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
    public partial class Table_Seating : Form
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();

        int idMeja;
        string namaMeja;

        
        public Table_Seating(int tableId, string name)
        {
            InitializeComponent();
            idMeja = tableId;
            namaMeja = name;
        }

        private void Table_Seating_Load(object sender, EventArgs e)
        {
            
            this.Text = $"Table Seating Detail - [{namaMeja}]";

         
            var trans = db.Transactions.FirstOrDefault(t => t.TableID == idMeja && t.Status == "Occupied");

            if (trans != null)
            {
                textBox1.Text = trans.CustomerName;

                textBox1.Enabled = false;
                comboBox1.Enabled = false;
                numericUpDown1.Enabled = false;
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            var trans = db.Transactions.FirstOrDefault(t => t.TableID == idMeja && t.Status == "Occupied");
            if (trans != null)
            {
                trans.Status = "Canceled";
                db.SaveChanges();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            var trans = db.Transactions.FirstOrDefault(t => t.TableID == idMeja && t.Status == "Occupied");
            if (trans != null)
            {
                trans.Status = "Finished";
                db.SaveChanges();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

       
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e) { }
    }
}