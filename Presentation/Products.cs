using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using BHX.Services.Product;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class Products : Form
    {
        private readonly ProductServices _services;
        private int _pageNumber = 1;
        private int _totalPages = 1;
        private const int PageSize = 10;
        private string _currentSearch = string.Empty;
        private int _pageIndex = 1;
        private bool _isLoading = false;
        private IReadOnlyList<ProductItemResponse> _currentItems = Array.Empty<ProductItemResponse>();

        public Products(ProductServices services)
        {
            InitializeComponent();
            _services = services;
            Load += Products_Load;
        }

        private async void Products_Load(object? sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            if (_isLoading) return;

            try
            {
                _isLoading = true;
                UseWaitCursor = true;
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
                btnSearch.Enabled = false;
                btnGoPage.Enabled = false;
                txtPageIndex.Enabled = false;

            var request = new PagingRequest
            {
                Search = _currentSearch,
                PageNumber = _pageNumber,
                PageIndex = _pageIndex,
                PageSize = PageSize
            };

            var result = await _services.GetProductAsync(request);

            // Dạng bảng
            _currentItems = result.Items;
            dataGridView1.DataSource = _currentItems;

            if (dataGridView1.Columns["ProductId"] != null)
                dataGridView1.Columns["ProductId"].Visible = false;
            if (dataGridView1.Columns["ProductVariantId"] != null)
                dataGridView1.Columns["ProductVariantId"].Visible = false;
            if (dataGridView1.Columns["ShopId"] != null)
                dataGridView1.Columns["ShopId"].Visible = false;
            if (dataGridView1.Columns["ImageUrl"] != null)
                dataGridView1.Columns["ImageUrl"].HeaderText = "Ảnh";

            // Dạng hộp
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

        private void RenderCards(IReadOnlyList<ProductItemResponse> items)
        {
            flowLayoutPanelCards.SuspendLayout();
            flowLayoutPanelCards.Controls.Clear();

            foreach (var item in items)
            {
                var card = new Panel
                {
                    Width = 180,
                    Height = 220,
                    Margin = new Padding(8),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = item
                };

                var picture = new PictureBox
                {
                    Width = 160,
                    Height = 120,
                    Top = 8,
                    Left = 8,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Gainsboro,
                    Tag = item
                };

                if (!string.IsNullOrWhiteSpace(item.ImageUrl))
                {
                    try
                    {
                        picture.LoadAsync(item.ImageUrl);
                    }
                    catch
                    {
                        // Nếu lỗi load ảnh thì giữ màu nền xám
                    }
                }

                var lblName = new Label
                {
                    AutoSize = false,
                    Top = picture.Bottom + 6,
                    Left = 8,
                    Width = 160,
                    Height = 40,
                    Text = item.ProductName,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Tag = item
                };

                var lblShop = new Label
                {
                    AutoSize = false,
                    Top = lblName.Bottom + 2,
                    Left = 8,
                    Width = 160,
                    Height = 18,
                    Text = item.ShopName,
                    ForeColor = Color.SteelBlue,
                    Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                    Tag = item
                };

                card.Click += Card_Click;
                picture.Click += Card_Click;
                lblName.Click += Card_Click;
                lblShop.Click += Card_Click;

                card.Controls.Add(picture);
                card.Controls.Add(lblName);
                card.Controls.Add(lblShop);

                flowLayoutPanelCards.Controls.Add(card);
            }

            flowLayoutPanelCards.ResumeLayout();
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
            _pageNumber = 1;
            await LoadProductsAsync();
        }

        private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
                _pageNumber = 1;
                await LoadProductsAsync();
            }
        }

        private async void btnPrev_Click(object? sender, EventArgs e)
        {
            if(_pageNumber == 1) btnPrev.Enabled = false;
            if (_pageNumber <= 1) return;
            _pageNumber--;
            _pageIndex = _pageNumber;
            await LoadProductsAsync();
        }

        private async void btnNext_Click(object? sender, EventArgs e)
        {
            if (_pageNumber == _totalPages) btnNext.Enabled = false;
            if (_pageNumber >= _totalPages) return;
            _pageNumber++;
            _pageIndex = _pageNumber;
            await LoadProductsAsync();
        }

        private async void btnGoPage_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPageIndex.Text, out var page))
            {
                txtPageIndex.Text = _pageNumber.ToString();
                return;
            }

            if (page < 1)
                page = 1;

            if (page > _totalPages)
                page = _totalPages;

            txtPageIndex.Text = page.ToString();

            _pageNumber = page;
            _pageIndex = page;
            await LoadProductsAsync();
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
            if (row?.DataBoundItem is ProductItemResponse item)
            {
                OpenProductDetail(item);
            }
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Tag is ProductItemResponse item)
            {
                OpenProductDetail(item);
            }
        }

        private void OpenProductDetail(ProductItemResponse item)
        {
            using var detail = new ProductDetail(item);
            detail.ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }
    }
}
