namespace HovSedhep
{
    partial class MainMenu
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.menuItemsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hovSedhepDatabaseDataSet = new HovSedhep.HovSedhepDatabaseDataSet();
            this.menuItemsTableAdapter = new HovSedhep.HovSedhepDatabaseDataSetTableAdapters.MenuItemsTableAdapter();
            this.tableAdapterManager = new HovSedhep.HovSedhepDatabaseDataSetTableAdapters.TableAdapterManager();
            this.hovSedhepDatabaseDataSet1 = new HovSedhep.HovSedhepDatabaseDataSet();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.menuItemsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(39, 358);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(117, 99);
            this.button3.TabIndex = 5;
            this.button3.Text = "History";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(39, 203);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(117, 99);
            this.button2.TabIndex = 4;
            this.button2.Text = "Menu";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(39, 48);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(117, 99);
            this.button1.TabIndex = 3;
            this.button1.Text = "Table Seating";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // menuItemsBindingSource
            // 
            this.menuItemsBindingSource.DataMember = "MenuItems";
            this.menuItemsBindingSource.DataSource = this.hovSedhepDatabaseDataSet;
            // 
            // hovSedhepDatabaseDataSet
            // 
            this.hovSedhepDatabaseDataSet.DataSetName = "HovSedhepDatabaseDataSet";
            this.hovSedhepDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // menuItemsTableAdapter
            // 
            this.menuItemsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = null;
            this.tableAdapterManager.EmployeesTableAdapter = null;
            this.tableAdapterManager.MenuItemsTableAdapter = this.menuItemsTableAdapter;
            this.tableAdapterManager.OrderDetailsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.RestaurantTablesTableAdapter = null;
            this.tableAdapterManager.TransactionsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = HovSedhep.HovSedhepDatabaseDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // hovSedhepDatabaseDataSet1
            // 
            this.hovSedhepDatabaseDataSet1.DataSetName = "HovSedhepDatabaseDataSet";
            this.hovSedhepDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(240, 48);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(738, 409);
            this.panel1.TabIndex = 6;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1049, 526);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainMenu";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.menuItemsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hovSedhepDatabaseDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private HovSedhepDatabaseDataSet hovSedhepDatabaseDataSet;
        private System.Windows.Forms.BindingSource menuItemsBindingSource;
        private HovSedhepDatabaseDataSetTableAdapters.MenuItemsTableAdapter menuItemsTableAdapter;
        private HovSedhepDatabaseDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private HovSedhepDatabaseDataSet hovSedhepDatabaseDataSet1;
        private System.Windows.Forms.Panel panel1;
    }
}