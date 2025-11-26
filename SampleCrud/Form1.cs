using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SampleCrud.DBHelper;
using System.Windows.Forms;

namespace SampleCrud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DBhelper.FillGrid("SELECT * FROM Products", dgv_ProductView);

            // Optional: Format price column
            if (dgv_ProductView.Columns.Contains("Price"))
            {
                dgv_ProductView.Columns["Price"].DefaultCellStyle.Format = "N2";
            }
        }


        private void ClearInputs()
        {
            tb_InputName.Clear();
            tb_InputPrice.Clear();
            tb_InputQuantity.Clear();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            string name = tb_InputName.Text;
            string price = tb_InputPrice.Text.Replace(",", ""); // sanitize commas
            string qty = tb_InputQuantity.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price) || string.IsNullOrWhiteSpace(qty))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            string query = $"INSERT INTO Products (Name, Price, Quantity) VALUES ('{name}', {price}, {qty})";
            DBhelper.ExecuteQuery(query);
            LoadData();
            ClearInputs();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (dgv_ProductView.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgv_ProductView.SelectedRows[0].Cells["ID"].Value);
                string name = tb_InputName.Text;
                string price = tb_InputPrice.Text.Replace(",", "");
                string qty = tb_InputQuantity.Text;

                string query = $"UPDATE Products SET Name='{name}', Price={price}, Quantity={qty} WHERE ID={id}";
                DBhelper.ExecuteQuery(query);
                LoadData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dgv_ProductView.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgv_ProductView.SelectedRows[0].Cells["ID"].Value);
                string query = $"DELETE FROM Products WHERE ID={id}";
                DBhelper.ExecuteQuery(query);
                LoadData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            ClearInputs();
            dgv_ProductView.ClearSelection();
        }

        private void dgv_ProductView_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_ProductView.SelectedRows.Count > 0)
            {
                tb_InputName.Text = dgv_ProductView.SelectedRows[0].Cells["Name"].Value?.ToString();
                tb_InputPrice.Text = dgv_ProductView.SelectedRows[0].Cells["Price"].Value?.ToString();
                tb_InputQuantity.Text = dgv_ProductView.SelectedRows[0].Cells["Quantity"].Value?.ToString();
            }
        }
    

        // Optional cleanup (not needed, just keep empty)
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e) { }
        private void tb_InputName_TextChanged(object sender, EventArgs e) { }
        private void tb_InputPrice_TextChanged(object sender, EventArgs e) { }
        private void tb_InputQuantity_TextChanged(object sender, EventArgs e) { }
        private void lbl_quantity_Click(object sender, EventArgs e) { }

        
    }
}
