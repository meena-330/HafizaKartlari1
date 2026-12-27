
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using HafizaKartlari1.Classes;

namespace HafizaKartlari1
{
    public partial class AuthForm : Form
    {
        private RoundedPanel rightPanel = null!;

        private RoundedButton loginTab = null!;
        private RoundedButton registerTab = null!;
        private RoundedButton actionButton = null!;

        private TextBox usernameTextBox = null!;
        private TextBox passwordTextBox = null!;
        private TextBox repeatPasswordTextBox = null!;

        private Label usernameLabel = null!;
        private Label passwordLabel = null!;
        private Label repeatPasswordLabel = null!;
        private Label titleLabel = null!;
        private Label subtitleLabel = null!;

        private bool isRegisterMode = false;

        private readonly Color burgundy =
            Color.FromArgb(105, 24, 48);

        private readonly Color cream =
            Color.FromArgb(255, 247, 235);

        private readonly Color darkText =
            Color.FromArgb(65, 38, 43);

        public static int CurrentUserId { get; private set; }

        public static string CurrentUsername { get; private set; } = "";

        public AuthForm()
        {
            InitializeComponent();

            Text = "Hafıza Kartları";

            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(1100, 700);

            MinimumSize = new Size(1100, 700);
            MaximumSize = new Size(1100, 700);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BackColor = burgundy;

            LoadBackground();
            CreateInterface();
        }
        private string GetImagePath(string fileName)
        {
            return Path.Combine(
                Application.StartupPath,
                "Images",
                fileName);
        }
 
        private Image? LoadImage(string fileName)
        {
            string path = GetImagePath(fileName);

            if (!File.Exists(path))
                return null;

            using (Image image = Image.FromFile(path))
            {
                return new Bitmap(image);
            }
        }

        private void LoadBackground()
        {
            Image? background =
                LoadImage("burgundy_heart_background.png");

            if (background != null)
            {
                BackgroundImage = background;
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                MessageBox.Show(
                    "Arka plan resmi bulunamadı:\n" +
                    GetImagePath("burgundy_heart_background.png"));
            }
        }
        private void CreateInterface()
        {
            Panel leftPanel = new Panel
            {
                Location = new Point(55, 55),
                Size = new Size(490, 590),
                BackColor = Color.Transparent
            };

            Controls.Add(leftPanel);

            PictureBox logoPicture = new PictureBox
            {
                Image = LoadImage("logo_kalp_yildiz.png"),
                Location = new Point(125, 190),
                Size = new Size(240, 200),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            leftPanel.Controls.Add(logoPicture);
            rightPanel = new RoundedPanel
            {
                Location = new Point(550, 50),
                Size = new Size(420, 550),
                BorderRadius = 28,
                BackColor = cream
            };

            Controls.Add(rightPanel);
            titleLabel = new Label
            {
                Text = "Hoş Geldiniz!",
                Location = new Point(30, 35),
                Size = new Size(360, 45),
                Font = new Font(
                    "Georgia",
                    23,
                    FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter
            };

            rightPanel.Controls.Add(titleLabel);
            subtitleLabel = new Label
            {
                Text = "Hesabınıza giriş yaparak oyuna başlayın.",
                Location = new Point(20, 82),
                Size = new Size(380, 30),
                Font = new Font("Segoe UI", 10),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleCenter
            };

            rightPanel.Controls.Add(subtitleLabel);
            loginTab = new RoundedButton
            {
                Text = "GİRİŞ YAP",
                Location = new Point(30, 130),
                Size = new Size(175, 45),
                BackColor = burgundy,
                ForeColor = Color.White,
                BorderRadius = 25,
                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            loginTab.Click += (s, e) => ChangeMode(false);

            rightPanel.Controls.Add(loginTab);
            registerTab = new RoundedButton
            {
                Text = "KAYIT OL",
                Location = new Point(215, 130),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(238, 226, 215),
                ForeColor = burgundy,
                BorderRadius = 25,
                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            registerTab.Click += (s, e) => ChangeMode(true);
            rightPanel.Controls.Add(registerTab);
            usernameLabel = CreateLabel("Kullanıcı Adı", 205);
            usernameTextBox = CreateTextBox(235);
            rightPanel.Controls.Add(usernameLabel);
            rightPanel.Controls.Add(usernameTextBox);
            passwordLabel = CreateLabel("Şifre", 290);
            passwordTextBox = CreateTextBox(320);
            passwordTextBox.UseSystemPasswordChar = true;
            rightPanel.Controls.Add(passwordLabel);
            rightPanel.Controls.Add(passwordTextBox);
            repeatPasswordLabel = CreateLabel("Şifre Tekrar", 375);
            repeatPasswordTextBox = CreateTextBox(405);
            repeatPasswordTextBox.UseSystemPasswordChar = true;
            repeatPasswordLabel.Visible = false;
            repeatPasswordTextBox.Visible = false;
            rightPanel.Controls.Add(repeatPasswordLabel);
            rightPanel.Controls.Add(repeatPasswordTextBox);
            actionButton = new RoundedButton
            {
                Text = "GİRİŞ YAP",
                Location = new Point(35, 435),
                Size = new Size(350, 55),
                BackColor = burgundy,
                ForeColor = Color.White,
                BorderRadius = 17,
                Font = new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            actionButton.Click += ActionButton_Click;
            rightPanel.Controls.Add(actionButton);
            Label bottomText = new Label
            {
                Text = "Hafızanı keşfet, eşleşmeleri bul!",
                Location = new Point(30, 510),
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleCenter
            };

            rightPanel.Controls.Add(bottomText);
        }
        private Label CreateLabel(string text, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(40, y),
                Size = new Size(340, 25),
                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),
                ForeColor = darkText
            };
        }
        private TextBox CreateTextBox(int y)
        {
            return new TextBox
            {
                Location = new Point(40, y),
                Size = new Size(340, 38),
                Font = new Font("Segoe UI", 11),
                ForeColor = darkText,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
        private void ChangeMode(bool register)
        {
            isRegisterMode = register;

            if (register)
            {
                subtitleLabel.Text =
                    "Hesap oluşturarak oyuna başlayın.";

                registerTab.BackColor = burgundy;
                registerTab.ForeColor = Color.White;

                loginTab.BackColor =
                    Color.FromArgb(238, 226, 215);

                loginTab.ForeColor = burgundy;

                repeatPasswordLabel.Visible = true;
                repeatPasswordTextBox.Visible = true;

                actionButton.Text = "KAYIT OL";
                actionButton.Location = new Point(35, 455);
            }
            else
            {
                titleLabel.Text = "Hoş Geldiniz!";

                subtitleLabel.Text =
                    "Hesabınıza giriş yaparak oyuna başlayın.";

                loginTab.BackColor = burgundy;
                loginTab.ForeColor = Color.White;

                registerTab.BackColor =
                    Color.FromArgb(238, 226, 215);

                registerTab.ForeColor = burgundy;

                repeatPasswordLabel.Visible = false;
                repeatPasswordTextBox.Visible = false;

                actionButton.Text = "GİRİŞ YAP";
                actionButton.Location = new Point(35, 435);
            }

            usernameTextBox.Clear();
            passwordTextBox.Clear();
            repeatPasswordTextBox.Clear();
        }
        private void ActionButton_Click(object? sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Lütfen bütün gerekli alanları doldurun.");

                return;
            }

            if (isRegisterMode)
            {
                RegisterUser(username, password);
            }
            else
            {
                LoginUser(username, password);
            }
        }
        private void RegisterUser(string username, string password)
        {
            string repeatPassword = repeatPasswordTextBox.Text;

            if (password.Length < 6)
            {
                MessageBox.Show(
                    "Şifre en az 6 karakter olmalıdır.");

                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            string savedPassword =
                Convert.ToBase64String(salt) + ":" +
                Convert.ToBase64String(hash);

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO Users
                        (Username, Password, CreatedAt)
                        VALUES
                        (@username, @password, @date);";

                    using (var command =
                        new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", username);

                        command.Parameters.AddWithValue(
                            "@password", savedPassword);

                        command.Parameters.AddWithValue(
                            "@date",
                            DateTime.Now.ToString(
                                "yyyy-MM-dd HH:mm:ss"));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Kaydınız başarıyla oluşturuldu!");

                ChangeMode(false);
            }
            catch (SqliteException ex)
                when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show(
                    "Bu kullanıcı adı zaten kullanılıyor.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }
        private void LoginUser(string username, string password)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "SELECT Id, Password FROM Users " +
                        "WHERE Username = @username;";

                    using (var command =
                        new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Kullanıcı adı veya şifre hatalı.");

                                return;
                            }

                            int userId = reader.GetInt32(0);

                            string savedPassword =
                                reader.GetString(1);

                            if (!VerifyPassword(
                                password,
                                savedPassword))
                            {
                                MessageBox.Show(
                                    "Kullanıcı adı veya şifre hatalı.");

                                return;
                            }

                            CurrentUserId = userId;
                            CurrentUsername = username;
                        }
                    }
                }
                Hide();

                MainMenuForm menu = new MainMenuForm();

                menu.FormClosed += (s, e) => Close();

                menu.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş sırasında hata oluştu: " + ex.Message);
            }
        }
            private bool VerifyPassword(
            string password,
            string savedPassword)
        {
            string[] parts = savedPassword.Split(':');

            if (parts.Length != 2)
                return false;

            byte[] salt =
                Convert.FromBase64String(parts[0]);

            byte[] savedHash =
                Convert.FromBase64String(parts[1]);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                savedHash,
                enteredHash);
        }
    }
    
    public class RoundedPanel : Panel
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 20;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width <= 0 || Height <= 0)
                return;

            using GraphicsPath path = new GraphicsPath();

            int r = Math.Min(
                BorderRadius,
                Math.Min(Width, Height));

            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(Width - r, 0, r, r, 270, 90);
            path.AddArc(
                Width - r,
                Height - r,
                r,
                r,
                0,
                90);

            path.AddArc(0, Height - r, r, r, 90, 90);

            path.CloseFigure();

            Region = new Region(path);
        }
    }
    public class RoundedButton : Button
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 15;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Width <= 0 || Height <= 0)
                return;

            using GraphicsPath path = new GraphicsPath();

            int r = Math.Min(
                BorderRadius,
                Math.Min(Width, Height));

            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(Width - r, 0, r, r, 270, 90);

            path.AddArc(
                Width - r,
                Height - r,
                r,
                r,
                0,
                90);

            path.AddArc(0, Height - r, r, r, 90, 90);

            path.CloseFigure();

            Region = new Region(path);
        }
    }
}
