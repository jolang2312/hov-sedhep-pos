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
    public partial class HistroyUc : UserControl
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();

        public HistroyUc()
        {
            InitializeComponent();
        }

        private void HistroyUc_Load(object sender, EventArgs e)
        {
          
            transactionsDataGridView.DataSource = db.Transactions.ToList();
        }

        private void transactionsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
               
                int transId = Convert.ToInt32(transactionsDataGridView.CurrentRow.Cells[0].Value);
                ordersDataGridView.DataSource = db.Orders.Where(o => o.TransactionID == transId).ToList();
            }
        }

        private void ordersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
               
                int orderId = Convert.ToInt32(ordersDataGridView.CurrentRow.Cells[0].Value);
                orderDetailsDataGridView.DataSource = db.OrderDetails.Where(od => od.OrderID == orderId).ToList();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void orderDetailsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void transactionDateDateTimePicker_ValueChanged(object sender, EventArgs e) { }
        private void tableIDTextBox_TextChanged(object sender, EventArgs e) { }

        private void HistroyUc_Load_1(object sender, EventArgs e)
        {

        }
    }
}