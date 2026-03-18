namespace BHX.Presentation
{
    partial class ShopDetail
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
            this.pictureBoxShop = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblOwnerName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dataGridViewProducts = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxShop
            // 
            this.pictureBoxShop.Location = new System.Drawing.Point(20, 20);
            this.pictureBoxShop.Name = "pictureBoxShop";
            this.pictureBoxShop.Size = new System.Drawing.Size(180, 180);
            this.pictureBoxShop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxShop.TabIndex = 0;
            this.pictureBoxShop.TabStop = false;
            // 
            // lblShopName
            // 
            this.lblShopName.AutoSize = false;
            this.lblShopName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblShopName.Location = new System.Drawing.Point(220, 30);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(400, 28);
            this.lblShopName.TabIndex = 1;
            this.lblShopName.Text = "Tên shop";
            // 
            // lblOwnerName
            // 
            this.lblOwnerName.AutoSize = false;
            this.lblOwnerName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblOwnerName.ForeColor = System.Drawing.Color.DimGray;
            this.lblOwnerName.Location = new System.Drawing.Point(220, 65);
            this.lblOwnerName.Name = "lblOwnerName";
            this.lblOwnerName.Size = new System.Drawing.Size(400, 25);
            this.lblOwnerName.TabIndex = 2;
            this.lblOwnerName.Text = "Chủ shop";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = false;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblDescription.Location = new System.Drawing.Point(220, 95);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(400, 60);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Mô tả shop";
            // 
            // dataGridViewProducts
            // 
            this.dataGridViewProducts.AllowUserToAddRows = false;
            this.dataGridViewProducts.AllowUserToDeleteRows = false;
            this.dataGridViewProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProducts.Location = new System.Drawing.Point(20, 210);
            this.dataGridViewProducts.MultiSelect = false;
            this.dataGridViewProducts.Name = "dataGridViewProducts";
            this.dataGridViewProducts.ReadOnly = true;
            this.dataGridViewProducts.RowHeadersVisible = false;
            this.dataGridViewProducts.RowTemplate.Height = 25;
            this.dataGridViewProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProducts.Size = new System.Drawing.Size(640, 200);
            this.dataGridViewProducts.TabIndex = 4;
            // 
            // ShopDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 431);
            this.Controls.Add(this.dataGridViewProducts);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblOwnerName);
            this.Controls.Add(this.lblShopName);
            this.Controls.Add(this.pictureBoxShop);
            this.Name = "ShopDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết shop";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxShop;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblOwnerName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.DataGridView dataGridViewProducts;
    }
}