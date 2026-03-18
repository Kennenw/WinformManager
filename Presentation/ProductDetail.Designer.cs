namespace BHX.Presentation
{
    partial class ProductDetail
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
            this.pictureBoxProduct = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblVariant = new System.Windows.Forms.Label();
            this.lblShop = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxProduct
            // 
            this.pictureBoxProduct.Location = new System.Drawing.Point(20, 20);
            this.pictureBoxProduct.Name = "pictureBoxProduct";
            this.pictureBoxProduct.Size = new System.Drawing.Size(240, 240);
            this.pictureBoxProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProduct.TabIndex = 0;
            this.pictureBoxProduct.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.AutoSize = false;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(280, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(400, 50);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Tên sản phẩm";
            // 
            // lblVariant
            // 
            this.lblVariant.AutoSize = false;
            this.lblVariant.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblVariant.ForeColor = System.Drawing.Color.DimGray;
            this.lblVariant.Location = new System.Drawing.Point(280, 90);
            this.lblVariant.Name = "lblVariant";
            this.lblVariant.Size = new System.Drawing.Size(400, 30);
            this.lblVariant.TabIndex = 2;
            this.lblVariant.Text = "Phiên bản";
            // 
            // lblShop
            // 
            this.lblShop.AutoSize = false;
            this.lblShop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblShop.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblShop.Location = new System.Drawing.Point(280, 130);
            this.lblShop.Name = "lblShop";
            this.lblShop.Size = new System.Drawing.Size(400, 30);
            this.lblShop.TabIndex = 3;
            this.lblShop.Text = "Cửa hàng";
            // 
            // ProductDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 320);
            this.Controls.Add(this.lblShop);
            this.Controls.Add(this.lblVariant);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pictureBoxProduct);
            this.Name = "ProductDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết sản phẩm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxProduct;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblVariant;
        private System.Windows.Forms.Label lblShop;
    }
}