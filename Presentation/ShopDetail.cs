using System;
using System.Windows.Forms;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class ShopDetail : Form
    {
        private readonly ShopDetailResponse _shop;

        public ShopDetail(ShopDetailResponse shop)
        {
            _shop = shop ?? throw new ArgumentNullException(nameof(shop));
            InitializeComponent();
            Load += ShopDetail_Load;
        }

        private void ShopDetail_Load(object? sender, EventArgs e)
        {
            Text = _shop.ShopName;
            lblShopName.Text = _shop.ShopName;
            lblOwnerName.Text = _shop.OwnerName;
            lblDescription.Text = _shop.Description ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(_shop.ImageUrl))
            {
                try { pictureBoxShop.LoadAsync(_shop.ImageUrl); } catch { }
            }

            dataGridViewProducts.DataSource = _shop.Products;
            if (dataGridViewProducts.Columns["ProductId"] != null)
                dataGridViewProducts.Columns["ProductId"].Visible = false;
            if (dataGridViewProducts.Columns["ShopId"] != null)
                dataGridViewProducts.Columns["ShopId"].Visible = false;
        }
    }
}