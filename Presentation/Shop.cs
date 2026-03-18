using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using BHX.Services.Shop;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class Shop : Form
    {
        private readonly ShopServices _services;
        private int _pageNumber = 1;
        private int _totalPages = 1;
        private const int PageSize = 10;
        private string _currentSearch = string.Empty;
        private bool _isLoading = false;
        private IReadOnlyList<ShopItemResponse> _currentItems = Array.Empty<ShopItemResponse>();

        public Shop(ShopServices services)
        {
            InitializeComponent();
            _services = services;
            Load += Shop_Load;
        }

        private async void Shop_Load(object? sender, EventArgs e)
        {
            await LoadShopsAsync();
        }

        private async Task LoadShopsAsync()
        {
            if (_isLoading) return;
            try
            {
                _isLoading = true;
                UseWaitCursor = true;

                btnPrev.Enabled = btnNext.Enabled = btnSearch.Enabled = btnGoPage.Enabled = false;
                txtPageIndex.Enabled = false;

                var request = new PagingRequest
                {
                    Search = _currentSearch,
                    PageNumber = _pageNumber,
                    PageSize = PageSize
                };

                var result = await _services.GetShopsAsync(request);
                _currentItems = result.Items;
                dataGridView1.DataSource = _currentItems;

                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].Visible = false;
                if (dataGridView1.Columns["ImageUrl"] != null)
                    dataGridView1.Columns["ImageUrl"].HeaderText = "Ảnh";

                RenderCards(_currentItems);

                _totalPages = result.TotalPages <= 0 ? 1 : result.TotalPages;
                lblPageInfo.Text = $"Trang {_pageNumber}/{_totalPages} - Tổng {result.TotalCount}";
                txtPageIndex.Text = _pageNumber.ToString();

                btnPrev.Enabled = _pageNumber > 1;
                btnNext.Enabled = _pageNumber < _totalPages;
            }
            finally
            {
                _isLoading = false;
                UseWaitCursor = false;
                btnSearch.Enabled = true;
                txtPageIndex.Enabled = true;
                btnPrev.Enabled = _pageNumber > 1;
                btnNext.Enabled = _pageNumber < _totalPages;
                btnGoPage.Enabled = true;
            }
        }

        private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
                _pageNumber = 1;
                await LoadShopsAsync();
            }
        }

        private void RenderCards(IReadOnlyList<ShopItemResponse> items)
        {
            flowLayoutPanelCards.SuspendLayout();
            flowLayoutPanelCards.Controls.Clear();

            foreach (var item in items)
            {
                var card = new Panel
                {
                    Width = 200,
                    Height = 220,
                    Margin = new Padding(8),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = item
                };

                var picture = new PictureBox
                {
                    Width = 180,
                    Height = 120,
                    Top = 8,
                    Left = 8,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Gainsboro,
                    Tag = item
                };

                if (!string.IsNullOrWhiteSpace(item.ImageUrl))
                {
                    try { picture.LoadAsync(item.ImageUrl); } catch { }
                }

                var lblName = new Label
                {
                    AutoSize = false,
                    Top = picture.Bottom + 6,
                    Left = 8,
                    Width = 180,
                    Height = 40,
                    Text = item.ShopName,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Tag = item
                };

                var lblOwner = new Label
                {
                    AutoSize = false,
                    Top = lblName.Bottom,
                    Left = 8,
                    Width = 180,
                    Height = 18,
                    Text = item.OwnerName,
                    ForeColor = Color.DimGray,
                    Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                    Tag = item
                };

                card.Click += Card_Click;
                picture.Click += Card_Click;
                lblName.Click += Card_Click;
                lblOwner.Click += Card_Click;

                card.Controls.Add(picture);
                card.Controls.Add(lblName);
                card.Controls.Add(lblOwner);

                flowLayoutPanelCards.Controls.Add(card);
            }

            flowLayoutPanelCards.ResumeLayout();
        }

        // Các handler tìm kiếm, phân trang, giống hệt Products.cs nhưng dùng LoadShopsAsync
        // ...

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
            _pageNumber = 1;
            await LoadShopsAsync();
        }

        private async void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_pageNumber <= 1) return;
            _pageNumber--;
            await LoadShopsAsync();
        }

        private async void btnNext_Click(object? sender, EventArgs e)
        {
            if (_pageNumber >= _totalPages) return;
            _pageNumber++;
            await LoadShopsAsync();
        }

        private async void btnGoPage_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPageIndex.Text, out var page))
            {
                txtPageIndex.Text = _pageNumber.ToString();
                return;
            }
            if (page < 1) page = 1;
            if (page > _totalPages) page = _totalPages;
            txtPageIndex.Text = page.ToString();
            _pageNumber = page;
            await LoadShopsAsync();
        }

        private void txtPageIndex_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnGoPage_Click(sender, EventArgs.Empty);
            }
        }

        private void dataGridView1_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[e.RowIndex];
            if (row?.DataBoundItem is ShopItemResponse item) OpenShopDetail(item);
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is ShopItemResponse item)
                OpenShopDetail(item);
        }

        private async void OpenShopDetail(ShopItemResponse item)
        {
            var detail = await _services.GetShopDetailAsync(item.Id);
            if (detail == null) return;
            using var form = new ShopDetail(detail);
            form.ShowDialog(this);
        }
    }
}