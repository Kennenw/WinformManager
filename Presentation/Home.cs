using BHX.Services.Auth;
using BHX.Services.DTOs;
using BHX.Services.Product;
using BHX.Services.Shop;
using BHX.Services.User;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BHX.Presentation
{
    public partial class Home : Form
    {
        private readonly AuthServices _authServices;
        private readonly ProductServices _productServices;
        private readonly UserServices _userServices;
        private readonly ShopServices _shopServices;
        private object? _currentUser;
        private Form? _currentChild;
        private Panel? _loginPanel;

        public Home(AuthServices authServices, ProductServices productServices, UserServices userServices, ShopServices shopServices)
        {
            _authServices = authServices ?? throw new ArgumentNullException(nameof(authServices));
            _productServices = productServices ?? throw new ArgumentNullException(nameof(productServices));
            _userServices = userServices ?? throw new ArgumentNullException(nameof(userServices));
            _shopServices = shopServices ?? throw new ArgumentNullException(nameof(userServices));
            InitializeComponent();
            InitializeLoginLayout();
            panelMain.Resize += PanelMain_Resize;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            var model = new LoginDTO
            {
                UserName = username,
                Password = password
            };

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ tài khoản và mật khẩu.";
                return;
            }

            var user = await _authServices.LoginAsync(model);

            if (user != null)
            {
                lblMessage.ForeColor = Color.ForestGreen;
                lblMessage.Text = "Đăng nhập thành công!";
                _currentUser = user;

                // Mặc định sau khi đăng nhập hiển thị danh sách sản phẩm
                ShowChild(new Products(_productServices));
            }
            else
            {
                lblMessage.ForeColor = Color.Firebrick;
                lblMessage.Text = "Tài khoản hoặc mật khẩu không đúng.";
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InitializeLoginLayout()
        {
            if (_loginPanel != null) return;

            _loginPanel = new Panel
            {
                Size = new Size(350, 290),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            _loginPanel.Controls.Add(lblMessage);
            _loginPanel.Controls.Add(btnLogin);
            _loginPanel.Controls.Add(txtPassword);
            _loginPanel.Controls.Add(labelPassword);
            _loginPanel.Controls.Add(txtUsername);
            _loginPanel.Controls.Add(labelUsername);
            _loginPanel.Controls.Add(labelTitle);

            panelMain.Controls.Clear();
            panelMain.Controls.Add(_loginPanel);
            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            if (_loginPanel == null) return;

            var x = (panelMain.ClientSize.Width - _loginPanel.Width) / 2;
            var y = (panelMain.ClientSize.Height - _loginPanel.Height) / 2;

            if (x < 0) x = 0;
            if (y < 0) y = 0;

            _loginPanel.Location = new Point(x, y);
        }

        private void PanelMain_Resize(object? sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void ShowLogin()
        {
            _currentChild?.Close();
            _currentChild = null;

            panelMain.Controls.Clear();

            if (_loginPanel == null)
            {
                InitializeLoginLayout();
            }
            else
            {
                panelMain.Controls.Add(_loginPanel);
                CenterLoginPanel();
            }
        }

        private void ShowChild(Form child)
        {
            _currentChild?.Close();
            _currentChild = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            panelMain.Controls.Clear();
            panelMain.Controls.Add(child);
            child.Show();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentUser is null)
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi xem danh sách user.", "Yêu cầu đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowChild(new Users(_userServices));
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChild(new Products(_productServices));
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLogin();
        }

        private void shopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChild(new Shop(_shopServices));
        }
    }
}
