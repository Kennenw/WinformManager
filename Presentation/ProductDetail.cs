using System;
using System.Windows.Forms;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class ProductDetail : Form
    {
        private readonly ProductItemResponse _product;

        public ProductDetail(ProductItemResponse product)
        {
            _product = product ?? throw new ArgumentNullException(nameof(product));
            InitializeComponent();
            Load += ProductDetail_Load;
        }

        private void ProductDetail_Load(object? sender, EventArgs e)
        {
            Text = _product.ProductName;
            lblName.Text = _product.ProductName;
            lblShop.Text = _product.ShopName;

            if (!string.IsNullOrWhiteSpace(_product.ImageUrl))
            {
                try
                {
                    pictureBoxProduct.LoadAsync(_product.ImageUrl);
                }
                catch
                {
                    // ignore image load failure
                }
            }
        }
    }
}
