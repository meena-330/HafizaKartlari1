using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using HafizaKartlari1.Classes;

namespace HafizaKartlari1
{
     public partial class MainMenuForm : Form
    {
        private readonly Color burgundy = Color.FromArgb(105, 24, 48);
        private readonly Color darkBurgundy = Color.FromArgb(75, 12, 31);
        private readonly Color gold = Color.FromArgb(224, 166, 65);
        private readonly Color cream = Color.FromArgb(255, 242, 224);
        private readonly Color lightCream = Color.FromArgb(255, 249, 240);
        private readonly Color darkText = Color.FromArgb(75, 35, 45);
        private readonly Color pink = Color.FromArgb(204, 91, 119);

        private Panel navigationPanel = null!;
        private Panel contentPanel = null!;

        private MenuButton homeButton = null!;
        private MenuButton profileButton = null!;
        private MenuButton statisticsButton = null!;
        private MenuButton exitButton = null!;

        public MainMenuForm()
        {
            InitializeComponent();

            Text = "Hafıza Kartları";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(1100, 700);
            MaximumSize = new Size(1100, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = darkBurgundy;
            DoubleBuffered = true;

            LoadBackground();
            CreateNavigation();
            CreateContentPanel();
            ShowHomePage();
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

            using (Image original = Image.FromFile(path))
            {
                return new Bitmap(original);
            }
        }

        private void LoadBackground()
        {
            Image? background = LoadImage("arkaplan2.png");

            if (background != null)
            {
                BackgroundImage = background;
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                BackColor = darkBurgundy;
            }
        }
         private void CreateNavigation()
        {
            navigationPanel = new Panel
            {
                Location = new Point(40, 17),
                Size = new Size(1020, 70),
                BackColor = Color.FromArgb(225, 75, 12, 30)
            };

            Controls.Add(navigationPanel);

            homeButton = CreateMenuButton(
                "Ana Menü", null, 12, 12, 155);

            profileButton = CreateMenuButton(
                "Profilim", "icon_kullanici.png", 185, 12, 190);

            statisticsButton = CreateMenuButton(
                "İstatistikler", "icon_istatistik.png", 395, 12, 225);
            exitButton = CreateMenuButton(
                "Çıkış", "icon_cikis.png", 825, 12, 180);

            homeButton.Click += (s, e) => ShowHomePage();
            profileButton.Click += (s, e) => ShowProfilePage();
            statisticsButton.Click += (s, e) => ShowStatisticsPage();
            exitButton.Click += (s, e) => ConfirmExit();

            navigationPanel.Controls.Add(homeButton);
            navigationPanel.Controls.Add(profileButton);
            navigationPanel.Controls.Add(statisticsButton);
            navigationPanel.Controls.Add(exitButton);
        }

        private MenuButton CreateMenuButton(
            string text,
            string? imageName,
            int x,
            int y,
            int width)
        {
            MenuButton button = new MenuButton
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 46),
                BackColor = burgundy,
                ForeColor = cream,
                BorderRadius = 15,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(145, 45, 65);

            if (imageName != null)
            {
                Image? icon = LoadImage(imageName);

                if (icon != null)
                {
                    button.IconImage = new Bitmap(icon, 25, 25);
                    icon.Dispose();
                }
            }

            return button;
        }

        private void SetActiveNavigation(MenuButton activeButton)
        {
            MenuButton[] buttons =
            {
                homeButton,
                profileButton,
                statisticsButton
            };

            foreach (MenuButton button in buttons)
            {
                button.BackColor = burgundy;
                button.ForeColor = cream;
            }

            activeButton.BackColor = cream;
            activeButton.ForeColor = burgundy;
        }

       

        private void CreateContentPanel()
        {
            contentPanel = new Panel
            {
                Location = new Point(40, 105),
                Size = new Size(1020, 555),
                BackColor = Color.Transparent
            };

            Controls.Add(contentPanel);
        }

        private void ClearContent()
        {
            foreach (Control control in contentPanel.Controls)
            {
                control.Dispose();
            }

            contentPanel.Controls.Clear();
        }

        private Label CreateTitle(string text, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(1020, 55),
                Font = new Font("Georgia", 25, FontStyle.Bold),
                ForeColor = cream,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
        }
        private void ShowHomePage()
        {
            ClearContent();
            SetActiveNavigation(homeButton);

            contentPanel.Controls.Add(
                CreateTitle("Bir Seviye Seç", 15));

            PictureBox level1 = new PictureBox
            {
                Image = LoadImage("level1_card.png"),
                Location = new Point(205, 78),
                Size = new Size(270, 390),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            PictureBox level2 = new PictureBox
            {
                Image = LoadImage("level2_card.png"),
                Location = new Point(545, 78),
                Size = new Size(270, 390),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            level1.Click += (s, e) => StartLevel(1);
            level2.Click += (s, e) => StartLevel(2);

            contentPanel.Controls.Add(level1);
            contentPanel.Controls.Add(level2);

            Label info = new Label
            {
                Text = "Hafızanı test et ve eşleşmeleri bul!",
                Location = new Point(0, 490),
                Size = new Size(1020, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = cream,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            contentPanel.Controls.Add(info);
        }
        private void StartLevel(int levelNumber)
        {
            Hide();

            using (GameForm gameForm = new GameForm(levelNumber))
            {
                gameForm.ShowDialog();
            }

            Show();
            Activate();
            ShowHomePage();
        }
        private void ShowProfilePage()
        {
            ClearContent();
            SetActiveNavigation(profileButton);

            contentPanel.Controls.Add(
                CreateTitle("Profilim", 8));
            ShadowPanel profileCard = new ShadowPanel
            {
                Location = new Point(160, 82),
                Size = new Size(650, 435),
                BorderRadius = 100,
                BackColor = cream
            };
            contentPanel.Controls.Add(profileCard);
            PictureBox avatar = new PictureBox
            {
                Image = LoadImage("profile_avatar.png"),
                Location = new Point(45, 95),
                Size = new Size(185, 185),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            profileCard.Controls.Add(avatar);
            Label profileTag = new Label
            {
                Text = "OYUNCU PROFİLİ",
                Location = new Point(35, 285),
                Size = new Size(205, 28),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            profileCard.Controls.Add(profileTag);
            Label username = new Label
            {
                Text = AuthForm.CurrentUsername,
                Location = new Point(260, 55),
                Size = new Size(390, 55),
                Font = new Font("Georgia", 22, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            profileCard.Controls.Add(username);

            Label subtitle = new Label
            {
                Text = "Hafıza Kartları Oyuncusu",
                Location = new Point(260, 108),
                Size = new Size(390, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(145, 88, 82),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            profileCard.Controls.Add(subtitle);
            Panel separator = new Panel
            {
                Location = new Point(285, 145),
                Size = new Size(340, 3),
                BackColor = gold
            };

            profileCard.Controls.Add(separator);

            AddProfileInformation(
                profileCard,
                "Kullanıcı Adı",
                AuthForm.CurrentUsername,
                175);

            AddProfileInformation(
                profileCard,
                "Kayıt Tarihi",
                GetUserCreatedAt(),
                240);

            AddProfileInformation(
                profileCard,
                "Tamamlanan Oyun",
                GetTotalGames().ToString(),
                305);

            Label footer = new Label
            {
                Text = "Her eşleşme yeni bir başarı!",
                Location = new Point(35, 385),
                Size = new Size(620, 28),
                Font = new Font("Georgia", 11, FontStyle.Italic),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            profileCard.Controls.Add(footer);
        }


        private void AddProfileInformation(
            Panel parent,
            string title,
            string value,
            int y)
        {
            ShadowPanel infoPanel = new ShadowPanel
            {
                Location = new Point(270, y),
                Size = new Size(365, 48),
                BorderRadius = 12,
                BackColor = lightCream
            };

            Label label = new Label
            {
                Text = title,
                Location = new Point(12, 3),
                Size = new Size(125, 40),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(145, 88, 82),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            Label valueLabel = new Label
            {
                Text = value,
                Location = new Point(135, 3),
                Size = new Size(215, 40),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            infoPanel.Controls.Add(label);
            infoPanel.Controls.Add(valueLabel);
            parent.Controls.Add(infoPanel);
        }

        private string GetUserCreatedAt()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "SELECT CreatedAt FROM Users WHERE Id = @id;";

                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", AuthForm.CurrentUserId);

                        object? result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            return "Bilinmiyor";

                        return Convert.ToString(result) ?? "Bilinmiyor";
                    }
                }
            }
            catch
            {
                return "Bilinmiyor";
            }
        }
        private void ShowStatisticsPage()
        {
            ClearContent();
            SetActiveNavigation(statisticsButton);

            contentPanel.Controls.Add(
                CreateTitle("Performansını İncele", 5));

            List<GameRecord> records = GetGameRecords();

            int totalGames = records.Count;
            int bestScore = records.Count > 0
                ? records.Max(x => x.Score)
                : 0;

            int totalSeconds = records.Sum(x => x.Duration);

            CreateStatCard(
                "Toplam Oyun",
                totalGames.ToString(),
                35);

            CreateStatCard(
                "En Yüksek Puan",
                bestScore.ToString(),
                370);

            CreateStatCard(
                "Toplam Süre",
                FormatDuration(totalSeconds),
                705);
            Label chartTitle = new Label
            {
                Text = "Oyun Puanların",
                Location = new Point(45, 165),
                Size = new Size(430, 30),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = cream,
                BackColor = Color.Transparent
            };

            contentPanel.Controls.Add(chartTitle);
            MenuPerformanceChart chart = new MenuPerformanceChart
            {
                Location = new Point(45, 200),
                Size = new Size(430, 190),
                BackColor = Color.FromArgb(225, 76, 12, 32),
                Scores = records
                    .OrderBy(x => x.PlayedAt)
                    .TakeLast(5)
                    .Select(x => x.Score)
                    .ToList()
            };

            contentPanel.Controls.Add(chart);
            Label historyTitle = new Label
            {
                Text = "Oyun Geçmişi",
                Location = new Point(535, 165),
                Size = new Size(430, 30),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = cream,
                BackColor = Color.Transparent
            };

            contentPanel.Controls.Add(historyTitle);
            DataGridView historyGrid = new DataGridView
            {
                Location = new Point(535, 200),
                Size = new Size(430, 190),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = cream,
                BorderStyle = BorderStyle.None,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                GridColor = Color.FromArgb(230, 210, 190)
            };

            historyGrid.EnableHeadersVisualStyles = false;

            historyGrid.ColumnHeadersDefaultCellStyle.BackColor = burgundy;
            historyGrid.ColumnHeadersDefaultCellStyle.ForeColor = cream;
            historyGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            historyGrid.DefaultCellStyle.BackColor = lightCream;
            historyGrid.DefaultCellStyle.ForeColor = darkText;
            historyGrid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            historyGrid.DefaultCellStyle.SelectionBackColor = pink;
            historyGrid.DefaultCellStyle.SelectionForeColor = darkText;

            historyGrid.Columns.Add("Date", "Tarih");
            historyGrid.Columns.Add("Level", "Seviye");
            historyGrid.Columns.Add("Score", "Puan");
            historyGrid.Columns.Add("Duration", "Süre");

            foreach (GameRecord record in records
                .OrderByDescending(x => x.PlayedAt)
                .Take(5))
            {
                historyGrid.Rows.Add(
                    record.PlayedAt,
                    record.Level,
                    record.Score,
                    FormatDuration(record.Duration));
            }

            contentPanel.Controls.Add(historyGrid);
            MenuButton csvButton = CreateExportButton(
                "CSV Olarak Kaydet", 245);

            MenuButton txtButton = CreateExportButton(
                "TXT Olarak Kaydet", 535);

            csvButton.Click += (s, e) => ExportCsv();
            txtButton.Click += (s, e) => ExportTxt();

            contentPanel.Controls.Add(csvButton);
            contentPanel.Controls.Add(txtButton);

            Label note = new Label
            {
                Text = "Oyun sonuçların hesabına özel olarak saklanır.",
                Location = new Point(0, 485),
                Size = new Size(1020, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = cream,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            contentPanel.Controls.Add(note);
        }

        private void CreateStatCard(
            string title,
            string value,
            int x)
        {
            ShadowPanel card = new ShadowPanel
            {
                Location = new Point(x, 65),
                Size = new Size(280, 85),
                BorderRadius = 16,
                BackColor = Color.FromArgb(225, 76, 12, 32)
            };

            Label label = new Label
            {
                Text = title + "\n" + value,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = cream,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            card.Controls.Add(label);
            contentPanel.Controls.Add(card);
        }

        private MenuButton CreateExportButton(
            string text,
            int x)
        {
            MenuButton button = new MenuButton
            {
                Text = text,
                Location = new Point(x, 415),
                Size = new Size(240, 48),
                BorderRadius = 15,
                BackColor = burgundy,
                ForeColor = cream,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            return button;
        }
        private List<GameRecord> GetGameRecords()
        {
            List<GameRecord> records = new List<GameRecord>();

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT Level, Score, Duration, PlayedAt
                        FROM GameResults
                        WHERE UserId = @userId
                        ORDER BY Id DESC;";

                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userId", AuthForm.CurrentUserId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                records.Add(new GameRecord
                                {
                                    Level = reader.GetString(0),
                                    Score = reader.GetInt32(1),
                                    Duration = reader.GetInt32(2),
                                    PlayedAt = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İstatistikler okunamadı:\n" + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            return records;
        }

        private int GetTotalGames()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "SELECT COUNT(*) FROM GameResults WHERE UserId = @id;";

                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", AuthForm.CurrentUserId);

                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private string FormatDuration(int seconds)
        {
            return $"{seconds / 60:D2}:{seconds % 60:D2}";
        }
        private void ExportCsv()
        {
            List<GameRecord> records = GetGameRecords();

            if (records.Count == 0)
            {
                MessageBox.Show(
                    "Henüz dışa aktarılacak oyun kaydı bulunmuyor.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Oyun Geçmişini Kaydet";
                dialog.Filter = "CSV Dosyası (*.csv)|*.csv";
                dialog.FileName = "Oyun_Gecmisim.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer = new StreamWriter(
                        dialog.FileName,
                        false,
                        new UTF8Encoding(true)))
                    {
                        writer.WriteLine("Tarih,Seviye,Puan,Sure");

                        foreach (GameRecord record in records)
                        {
                            writer.WriteLine(
                                $"{EscapeCsv(record.PlayedAt)}," +
                                $"{EscapeCsv(record.Level)}," +
                                $"{record.Score}," +
                                $"{record.Duration}");
                        }
                    }

                    MessageBox.Show(
                        "CSV dosyası başarıyla kaydedildi.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Dosya kaydedilemedi:\n" + ex.Message);
                }
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        private void ExportTxt()
        {
            List<GameRecord> records = GetGameRecords();

            if (records.Count == 0)
            {
                MessageBox.Show(
                    "Henüz dışa aktarılacak oyun kaydı bulunmuyor.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Oyun Geçmişini Kaydet";
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = "Oyun_Gecmisim.txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer = new StreamWriter(
                        dialog.FileName,
                        false,
                        Encoding.UTF8))
                    {
                        writer.WriteLine("HAFIZA KARTLARI - OYUN GEÇMİŞİ");
                        writer.WriteLine("--------------------------------");
                        writer.WriteLine(
                            "Kullanıcı: " + AuthForm.CurrentUsername);
                        writer.WriteLine(
                            "Rapor Tarihi: " + DateTime.Now);
                        writer.WriteLine();

                        foreach (GameRecord record in records)
                        {
                            writer.WriteLine("Tarih: " + record.PlayedAt);
                            writer.WriteLine("Seviye: " + record.Level);
                            writer.WriteLine("Puan: " + record.Score);
                            writer.WriteLine(
                                "Süre: " + FormatDuration(record.Duration));
                            writer.WriteLine("--------------------------------");
                        }
                    }

                    MessageBox.Show(
                        "TXT dosyası başarıyla kaydedildi.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Dosya kaydedilemedi:\n" + ex.Message);
                }
            }
        }
        private void ConfirmExit()
        {
            using (MenuExitForm dialog = new MenuExitForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.Yes)
                {
                    Application.Restart();
                }
            }
        }
    }
    public class GameRecord
    {
        public string Level { get; set; } = "";
        public int Score { get; set; }
        public int Duration { get; set; }
        public string PlayedAt { get; set; } = "";
    }
    public class ShadowPanel : Panel
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 20;

        public ShadowPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle shadowRect = new Rectangle(
                4, 5, Width - 10, Height - 10);

            Rectangle panelRect = new Rectangle(
                0, 0, Width - 7, Height - 7);

            using GraphicsPath shadowPath =
                CreateRoundPath(shadowRect, BorderRadius);

            using SolidBrush shadowBrush =
                new SolidBrush(Color.FromArgb(45, 25, 5, 15));

            e.Graphics.FillPath(shadowBrush, shadowPath);

            using GraphicsPath panelPath =
                CreateRoundPath(panelRect, BorderRadius);

            using SolidBrush panelBrush =
                new SolidBrush(BackColor);

            e.Graphics.FillPath(panelBrush, panelPath);

            using Pen borderPen =
                new Pen(Color.FromArgb(230, 220, 190), 1);

            e.Graphics.DrawPath(borderPen, panelPath);

            base.OnPaint(e);
        }

        private GraphicsPath CreateRoundPath(
            Rectangle rect,
            int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = Math.Min(
                radius * 2,
                Math.Min(rect.Width, rect.Height));

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(
                rect.Right - diameter,
                rect.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                rect.X,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();
            return path;
        }
    }
    public class MenuButton : Button
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 14;

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Image? IconImage { get; set; }

        public MenuButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(
                0, 0, Width - 1, Height - 1);

            using GraphicsPath path = new GraphicsPath();

            int diameter = Math.Min(
                BorderRadius * 2,
                Math.Min(rect.Width, rect.Height));

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(
                rect.Right - diameter,
                rect.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                rect.X,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            Region = new Region(path);

            using SolidBrush brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);

            Rectangle textRect = rect;

            if (IconImage != null)
            {
                int iconX = 18;
                int iconY = (Height - IconImage.Height) / 2;

                e.Graphics.DrawImage(
                    IconImage,
                    new Rectangle(
                        iconX,
                        iconY,
                        IconImage.Width,
                        IconImage.Height));

                textRect = new Rectangle(
                    IconImage.Width + 24,
                    0,
                    Width - IconImage.Width - 30,
                    Height);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                textRect,
                ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }
    }
    public class MenuPerformanceChart : Panel
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<int> Scores { get; set; } = new List<int>();

        public MenuPerformanceChart()
        {
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using Font font =
                new Font("Segoe UI", 8, FontStyle.Bold);

            using Pen gridPen =
                new Pen(Color.FromArgb(120, 255, 239, 218), 1);

            using SolidBrush textBrush =
                new SolidBrush(Color.FromArgb(255, 242, 224));

            using SolidBrush barBrush =
                new SolidBrush(Color.FromArgb(224, 166, 65));

            int left = 40;
            int top = 15;
            int bottom = Height - 30;
            int chartHeight = bottom - top;
            int chartWidth = Width - left - 15;

            if (chartHeight <= 0 || chartWidth <= 0)
                return;

            for (int i = 0; i <= 4; i++)
            {
                int y = top + chartHeight * i / 4;

                g.DrawLine(
                    gridPen,
                    left,
                    y,
                    Width - 8,
                    y);

                g.DrawString(
                    (100 - i * 25).ToString(),
                    font,
                    textBrush,
                    3,
                    y - 8);
            }

            if (Scores.Count == 0)
            {
                g.DrawString(
                    "Henüz oyun kaydı bulunmuyor.",
                    font,
                    textBrush,
                    left + 65,
                    top + 65);

                return;
            }

            int spacing = chartWidth / Scores.Count;
            int barWidth = Math.Min(42, spacing / 2);

            for (int i = 0; i < Scores.Count; i++)
            {
                int score = Math.Max(0, Math.Min(100, Scores[i]));
                int barHeight = score * chartHeight / 100;

                int x = left + i * spacing +
                    (spacing - barWidth) / 2;

                int y = bottom - barHeight;

                g.FillRectangle(
                    barBrush,
                    x,
                    y,
                    barWidth,
                    barHeight);

                g.DrawString(
                    score.ToString(),
                    font,
                    textBrush,
                    x,
                    y - 18);

                g.DrawString(
                    (i + 1).ToString(),
                    font,
                    textBrush,
                    x + 12,
                    bottom + 5);
            }
        }
    }
    public class MenuExitForm : Form
    {
        private readonly Color burgundy =
            Color.FromArgb(105, 24, 48);

        private readonly Color cream =
            Color.FromArgb(255, 242, 224);

        private readonly Color darkText =
            Color.FromArgb(75, 35, 45);

        public MenuExitForm()
        {
            Text = "Çıkış";
            ClientSize = new Size(420, 220);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = cream;

            ShadowPanel card = new ShadowPanel
            {
                Location = new Point(12, 12),
                Size = new Size(390, 190),
                BorderRadius = 22,
                BackColor = cream
            };

            Controls.Add(card);

            Label title = new Label
            {
                Text = "Çıkış yapmak istiyor musun?",
                Location = new Point(15, 25),
                Size = new Size(360, 40),
                Font = new Font("Georgia", 15, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            card.Controls.Add(title);

            Label description = new Label
            {
                Text = "Hesabından çıkış yapıp giriş ekranına döneceksin.",
                Location = new Point(20, 75),
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 9),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            card.Controls.Add(description);

            MenuButton yesButton = new MenuButton
            {
                Text = "Evet, Çıkış Yap",
                Location = new Point(30, 130),
                Size = new Size(155, 40),
                BorderRadius = 12,
                BackColor = burgundy,
                ForeColor = cream,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                DialogResult = DialogResult.Yes
            };

            MenuButton noButton = new MenuButton
            {
                Text = "Vazgeç",
                Location = new Point(200, 130),
                Size = new Size(155, 40),
                BorderRadius = 12,
                BackColor = Color.FromArgb(235, 215, 197),
                ForeColor = burgundy,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                DialogResult = DialogResult.No
            };

            card.Controls.Add(yesButton);
            card.Controls.Add(noButton);

            AcceptButton = noButton;
            CancelButton = noButton;
        }
    }
}
