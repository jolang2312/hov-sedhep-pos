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
    public partial class AssignTable : Form
    {
        
        private readonly HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();

       
        private int selectedTableId;
        private int tableCapacity;
        private string tableName;

        
        public AssignTable(int tableId, string name, int capacity)
        {
            InitializeComponent();
            this.selectedTableId = tableId;
            this.tableName = name;
            this.tableCapacity = capacity;
        }

        private void AssignTable_Load(object sender, EventArgs e)
        {
            
            this.Text = $"Assign Table - [{tableName}]";

            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 6;
            numericUpDown1.Value = 1;

        
            var waitresses = db.Employees.Where(emp => emp.Role == "Waitress").ToList();
            comboBox1.DataSource = waitresses;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "EmployeeID";
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            int paxSize = (int)numericUpDown1.Value;
            string customerName = textBox1.Text.Trim();

           
            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Customer Name must be filled!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (paxSize > tableCapacity)
            {
                MessageBox.Show($"This table only accommodates up to {tableCapacity} pax. Please select a larger table.", "Capacity Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            try
            {
                Transaction newTransaction = new Transaction
                {
                    TableID = selectedTableId,
                    CustomerName = customerName,
                    TransactionDate = DateTime.Now,
                    Status = "Occupied" 
                };

                db.Transactions.Add(newTransaction);
                db.SaveChanges();

                
                MessageBox.Show("Table assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

     
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}