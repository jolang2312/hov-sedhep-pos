namespace HovSedhep
{
    partial class HistroyUc
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label tableIDLabel;
            System.Windows.Forms.Label transactionDateLabel;
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.orderDetailsDataGridView = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ordersDataGridView = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.transactionsDataGridView = new System.Windows.Forms.DataGridView();
            this.ColTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button4 = new System.Windows.Forms.Button();
            this.tableIDTextBox = new System.Windows.Forms.TextBox();
            this.transactionDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            tableIDLabel = new System.Windows.Forms.Label();
            transactionDateLabel = new System.Windows.Forms.Label();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderDetailsDataGridView)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transactionsDataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableIDLabel
            // 
            tableIDLabel.AutoSize = true;
            tableIDLabel.Location = new System.Drawing.Point(6, 60);
            tableIDLabel.Name = "tableIDLabel";
            tableIDLabel.Size = new System.Drawing.Size(86, 16);
            tableIDLabel.TabIndex = 0;
            tableIDLabel.Text = "Table Name:";
            // 
            // transactionDateLabel
            // 
            transactionDateLabel.AutoSize = true;
            transactionDateLabel.Location = new System.Drawing.Point(6, 32);
            transactionDateLabel.Name = "transactionDateLabel";
            transactionDateLabel.Size = new System.Drawing.Size(39, 16);
            transactionDateLabel.TabIndex = 2;
            transactionDateLabel.Text = "Date:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.orderDetailsDataGridView);
            this.groupBox4.Location = new System.Drawing.Point(63, 564);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(789, 165);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Order Detail";
            // 
            // orderDetailsDataGridView
            // 
            this.orderDetailsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderDetailsDataGridView.Location = new System.Drawing.Point(15, 33);
            this.orderDetailsDataGridView.Name = "orderDetailsDataGridView";
            this.orderDetailsDataGridView.RowHeadersWidth = 51;
            this.orderDetailsDataGridView.RowTemplate.Height = 24;
            this.orderDetailsDataGridView.Size = new System.Drawing.Size(774, 129);
            this.orderDetailsDataGridView.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.ordersDataGridView);
            this.groupBox3.Location = new System.Drawing.Point(63, 370);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(789, 188);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Order";
            // 
            // ordersDataGridView
            // 
            this.ordersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ordersDataGridView.Location = new System.Drawing.Point(30, 21);
            this.ordersDataGridView.Name = "ordersDataGridView";
            this.ordersDataGridView.RowHeadersWidth = 51;
            this.ordersDataGridView.RowTemplate.Height = 24;
            this.ordersDataGridView.Size = new System.Drawing.Size(732, 138);
            this.ordersDataGridView.TabIndex = 0;
            this.ordersDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ordersDataGridView_CellContentClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.transactionsDataGridView);
            this.groupBox2.Location = new System.Drawing.Point(63, 159);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(789, 192);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Transaction";
            // 
            // transactionsDataGridView
            // 
            this.transactionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.transactionsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColTotal});
            this.transactionsDataGridView.Location = new System.Drawing.Point(9, 29);
            this.transactionsDataGridView.Name = "transactionsDataGridView";
            this.transactionsDataGridView.RowHeadersWidth = 51;
            this.transactionsDataGridView.RowTemplate.Height = 24;
            this.transactionsDataGridView.Size = new System.Drawing.Size(774, 157);
            this.transactionsDataGridView.TabIndex = 0;
            this.transactionsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.transactionsDataGridView_CellContentClick);
            // 
            // ColTotal
            // 
            this.ColTotal.DataPropertyName = "TransactionID";
            this.ColTotal.HeaderText = "Total price";
            this.ColTotal.MinimumWidth = 6;
            this.ColTotal.Name = "ColTotal";
            this.ColTotal.ReadOnly = true;
            this.ColTotal.Width = 125;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(tableIDLabel);
            this.groupBox1.Controls.Add(this.tableIDTextBox);
            this.groupBox1.Controls.Add(transactionDateLabel);
            this.groupBox1.Controls.Add(this.transactionDateDateTimePicker);
            this.groupBox1.Location = new System.Drawing.Point(63, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(789, 93);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.Location = new System.Drawing.Point(396, 59);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(86, 23);
            this.button4.TabIndex = 6;
            this.button4.Text = "Apply";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // tableIDTextBox
            // 
            this.tableIDTextBox.Location = new System.Drawing.Point(111, 60);
            this.tableIDTextBox.Name = "tableIDTextBox";
            this.tableIDTextBox.Size = new System.Drawing.Size(256, 22);
            this.tableIDTextBox.TabIndex = 1;
            this.tableIDTextBox.TextChanged += new System.EventHandler(this.tableIDTextBox_TextChanged);
            // 
            // transactionDateDateTimePicker
            // 
            this.transactionDateDateTimePicker.Location = new System.Drawing.Point(111, 32);
            this.transactionDateDateTimePicker.Name = "transactionDateDateTimePicker";
            this.transactionDateDateTimePicker.Size = new System.Drawing.Size(256, 22);
            this.transactionDateDateTimePicker.TabIndex = 3;
            this.transactionDateDateTimePicker.ValueChanged += new System.EventHandler(this.transactionDateDateTimePicker_ValueChanged);
            // 
            // HistroyUc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "HistroyUc";
            this.Size = new System.Drawing.Size(971, 776);
            this.Load += new System.EventHandler(this.HistroyUc_Load_1);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.orderDetailsDataGridView)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.transactionsDataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView orderDetailsDataGridView;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView ordersDataGridView;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView transactionsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTotal;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox tableIDTextBox;
        private System.Windows.Forms.DateTimePicker transactionDateDateTimePicker;
    }
}
