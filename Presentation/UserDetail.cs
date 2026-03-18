using System;
using System.Windows.Forms;
using BHX.Services.DTOs;

namespace BHX.Presentation
{
    public partial class UserDetail : Form
    {
        private readonly UserItemResponse _user;

        public UserDetail(UserItemResponse user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
            Load += UserDetail_Load;
        }

        private void UserDetail_Load(object? sender, EventArgs e)
        {
            Text = _user.FullName;
            lblFullName.Text = _user.FullName;
            lblUsername.Text = _user.Username;
            lblEmail.Text = _user.Email;
            lblPhone.Text = _user.Phone ?? "—";
            lblCreatedAt.Text = _user.CreatedAt.HasValue
                ? _user.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm")
                : "—";

            if (!string.IsNullOrWhiteSpace(_user.AvatarUrl))
            {
                try
                {
                    pictureBoxAvatar.LoadAsync(_user.AvatarUrl);
                }
                catch { }
            }
        }
    }
}
