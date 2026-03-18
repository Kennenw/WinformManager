using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using BHX.Services.User;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class Users : Form
    {
        private readonly UserServices _services;
        private int _pageNumber = 1;
        private int _totalPages = 1;
        private const int PageSize = 10;
        private string _currentSearch = string.Empty;
        private int _pageIndex = 1;
        private bool _isLoading = false;
        private IReadOnlyList<UserItemResponse> _currentItems = Array.Empty<UserItemResponse>();

        public Users(UserServices services)
        {
            InitializeComponent();
            _services = services;
            Load += Users_Load;
        }

        private async void Users_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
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

                var result = await _services.GetUsersAsync(request);

                _currentItems = result.Items;
                dataGridView1.DataSource = _currentItems;

                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].Visible = false;
                if (dataGridView1.Columns["AvatarUrl"] != null)
                    dataGridView1.Columns["AvatarUrl"].HeaderText = "Ảnh";
                if (dataGridView1.Columns["CreatedAt"] != null)
                    dataGridView1.Columns["CreatedAt"].HeaderText = "Ngày tạo";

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

        private void RenderCards(IReadOnlyList<UserItemResponse> items)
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

                if (!string.IsNullOrWhiteSpace(item.AvatarUrl))
                {
                    try
                    {
                        picture.LoadAsync(item.AvatarUrl);
                    }
                    catch { }
                }

                var lblName = new Label
                {
                    AutoSize = false,
                    Top = picture.Bottom + 6,
                    Left = 8,
                    Width = 160,
                    Height = 36,
                    Text = item.FullName,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Tag = item
                };

                var lblUsername = new Label
                {
                    AutoSize = false,
                    Top = lblName.Bottom,
                    Left = 8,
                    Width = 160,
                    Height = 18,
                    Text = item.Username,
                    ForeColor = Color.DimGray,
                    Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                    Tag = item
                };

                var lblEmail = new Label
                {
                    AutoSize = false,
                    Top = lblUsername.Bottom + 2,
                    Left = 8,
                    Width = 160,
                    Height = 18,
                    Text = item.Email,
                    ForeColor = Color.SteelBlue,
                    Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                    Tag = item
                };

                card.Click += Card_Click;
                picture.Click += Card_Click;
                lblName.Click += Card_Click;
                lblUsername.Click += Card_Click;
                lblEmail.Click += Card_Click;

                card.Controls.Add(picture);
                card.Controls.Add(lblName);
                card.Controls.Add(lblUsername);
                card.Controls.Add(lblEmail);

                flowLayoutPanelCards.Controls.Add(card);
            }

            flowLayoutPanelCards.ResumeLayout();
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
            _pageNumber = 1;
            await LoadUsersAsync();
        }

        private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _currentSearch = txtSearch.Text?.Trim() ?? string.Empty;
                _pageNumber = 1;
                await LoadUsersAsync();
            }
        }

        private async void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_pageNumber <= 1) return;
            _pageNumber--;
            _pageIndex = _pageNumber;
            await LoadUsersAsync();
        }

        private async void btnNext_Click(object? sender, EventArgs e)
        {
            if (_pageNumber >= _totalPages) return;
            _pageNumber++;
            _pageIndex = _pageNumber;
            await LoadUsersAsync();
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
            _pageIndex = page;
            await LoadUsersAsync();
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
            if (row?.DataBoundItem is UserItemResponse item)
            {
                OpenUserDetail(item);
            }
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Tag is UserItemResponse item)
            {
                OpenUserDetail(item);
            }
        }

        private void OpenUserDetail(UserItemResponse item)
        {
            using var detail = new UserDetail(item);
            detail.ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }
    }
}
