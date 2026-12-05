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
    public partial class MenuUC : UserControl
    {
        private readonly HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();

        public MenuUC()
        {
            InitializeComponent();
        }

        private void MenuUC_Load(object sender, EventArgs e)
        {
            var categories = db.Categories.ToList();

            
            Category allOption = new Category { CategoryID = 0, Name = "All" };
            categories.Insert(0, allOption);

            comboBox1.DataSource = categories;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "CategoryID";
            comboBox1.SelectedIndex = 0;

            LoadMenuData();
        }

        private void LoadMenuData()
        {
            int selectedCategoryId = Convert.ToInt32(comboBox1.SelectedValue);
            string keyword = nameTextBox.Text.Trim().ToLower();

            var query = db.MenuItems.Select(m => new {
                MenuID = m.MenuItemID,
                Category = m.Category.Name, 
                Name = m.Name,
                Price = m.Price,
                Description = m.Description
            }).AsQueryable();

            if (selectedCategoryId != 0)
            {
                query = db.MenuItems.Where(m => m.CategoryID == selectedCategoryId).Select(m => new {
                    MenuID = m.MenuItemID,
                    Category = m.Category.Name,
                    Name = m.Name,
                    Price = m.Price,
                    Description = m.Description
                });
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(q => q.Name.ToLower().Contains(keyword));
            }

            menuItemsDataGridView.DataSource = query.ToList();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue is int)
            {
                LoadMenuData();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadMenuData();
        }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void menuItemsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void tex_TextChanged(object sender, EventArgs e) { }
    }
}