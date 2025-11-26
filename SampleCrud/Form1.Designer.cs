namespace SampleCrud
{
    partial class Form1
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.lbl_Name = new System.Windows.Forms.Label();
            this.tb_InputName = new System.Windows.Forms.TextBox();
            this.tb_InputPrice = new System.Windows.Forms.TextBox();
            this.lbl_Product = new System.Windows.Forms.Label();
            this.tb_InputQuantity = new System.Windows.Forms.TextBox();
            this.lbl_quantity = new System.Windows.Forms.Label();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.dgv_ProductView = new System.Windows.Forms.DataGridView();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ProductView)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Name.Location = new System.Drawing.Point(62, 28);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(67, 22);
            this.lbl_Name.TabIndex = 2;
            this.lbl_Name.Text = "Name:";
            this.lbl_Name.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_InputName
            // 
            this.tb_InputName.Location = new System.Drawing.Point(145, 28);
            this.tb_InputName.Name = "tb_InputName";
            this.tb_InputName.Size = new System.Drawing.Size(200, 22);
            this.tb_InputName.TabIndex = 3;
            this.tb_InputName.TextChanged += new System.EventHandler(this.tb_InputName_TextChanged);
            // 
            // tb_InputPrice
            // 
            this.tb_InputPrice.Location = new System.Drawing.Point(145, 68);
            this.tb_InputPrice.Name = "tb_InputPrice";
            this.tb_InputPrice.Size = new System.Drawing.Size(200, 22);
            this.tb_InputPrice.TabIndex = 5;
            this.tb_InputPrice.TextChanged += new System.EventHandler(this.tb_InputPrice_TextChanged);
            // 
            // lbl_Product
            // 
            this.lbl_Product.AutoSize = true;
            this.lbl_Product.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product.Location = new System.Drawing.Point(44, 69);
            this.lbl_Product.Name = "lbl_Product";
            this.lbl_Product.Size = new System.Drawing.Size(62, 22);
            this.lbl_Product.TabIndex = 4;
            this.lbl_Product.Text = "Price:";
            this.lbl_Product.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // tb_InputQuantity
            // 
            this.tb_InputQuantity.Location = new System.Drawing.Point(145, 109);
            this.tb_InputQuantity.Name = "tb_InputQuantity";
            this.tb_InputQuantity.Size = new System.Drawing.Size(200, 22);
            this.tb_InputQuantity.TabIndex = 7;
            this.tb_InputQuantity.TextChanged += new System.EventHandler(this.tb_InputQuantity_TextChanged);
            // 
            // lbl_quantity
            // 
            this.lbl_quantity.AutoSize = true;
            this.lbl_quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_quantity.Location = new System.Drawing.Point(38, 107);
            this.lbl_quantity.Name = "lbl_quantity";
            this.lbl_quantity.Size = new System.Drawing.Size(91, 22);
            this.lbl_quantity.TabIndex = 6;
            this.lbl_quantity.Text = "Quantity:";
            this.lbl_quantity.Click += new System.EventHandler(this.lbl_quantity_Click);
            // 
            // btn_add
            // 
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(669, 109);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(108, 41);
            this.btn_add.TabIndex = 8;
            this.btn_add.Text = "ADD";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_update
            // 
            this.btn_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.Location = new System.Drawing.Point(555, 109);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(108, 41);
            this.btn_update.TabIndex = 9;
            this.btn_update.Text = "UPDATE";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // dgv_ProductView
            // 
            this.dgv_ProductView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ProductView.Location = new System.Drawing.Point(57, 167);
            this.dgv_ProductView.Name = "dgv_ProductView";
            this.dgv_ProductView.RowHeadersWidth = 51;
            this.dgv_ProductView.RowTemplate.Height = 24;
            this.dgv_ProductView.Size = new System.Drawing.Size(834, 291);
            this.dgv_ProductView.TabIndex = 11;
            this.dgv_ProductView.SelectionChanged += new System.EventHandler(this.dgv_ProductView_SelectionChanged);

            this.dgv_ProductView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_ProductView_SelectionChanged);
            // 
            // btn_delete
            // 
            this.btn_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.Location = new System.Drawing.Point(783, 109);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(108, 41);
            this.btn_delete.TabIndex = 12;
            this.btn_delete.Text = "DELETE";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_new
            // 
            this.btn_new.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_new.Location = new System.Drawing.Point(430, 109);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(108, 41);
            this.btn_new.TabIndex = 13;
            this.btn_new.Text = "NEW";
            this.btn_new.UseVisualStyleBackColor = true;
            this.btn_new.Click += new System.EventHandler(this.btn_new_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(973, 499);
            this.Controls.Add(this.btn_new);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.dgv_ProductView);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.tb_InputQuantity);
            this.Controls.Add(this.lbl_quantity);
            this.Controls.Add(this.tb_InputPrice);
            this.Controls.Add(this.lbl_Product);
            this.Controls.Add(this.tb_InputName);
            this.Controls.Add(this.lbl_Name);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ProductView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.TextBox tb_InputName;
        private System.Windows.Forms.TextBox tb_InputPrice;
        private System.Windows.Forms.Label lbl_Product;
        private System.Windows.Forms.TextBox tb_InputQuantity;
        private System.Windows.Forms.Label lbl_quantity;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.DataGridView dgv_ProductView;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_new;
    }
}