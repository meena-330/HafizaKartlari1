
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using HafizaKartlari1.Classes;

namespace HafizaKartlari1
{
    public partial class GameForm : Form
    {
        private readonly int selectedLevel;

        private readonly Color burgundy = Color.FromArgb(105, 24, 48);
        private readonly Color cream = Color.FromArgb(255, 247, 235);
        private readonly Color darkText = Color.FromArgb(75, 35, 45);

        private Panel headerPanel = null!;
        private Panel cardPanel = null!;

        private Label lblLevel = null!;
        private Label lblTime = null!;
        private Label lblScore = null!;

        private System.Windows.Forms.Timer gameTimer = null!;
        private System.Windows.Forms.Timer flipTimer = null!;

        private List<PictureBox> cards = new List<PictureBox>();
        private List<string> cardImages = new List<string>();

        private PictureBox? firstCard;
        private PictureBox? secondCard;

        private int remainingSeconds;
        private int score;
        private int matchedPairs;
        private int totalPairs;
        private int elapsedSeconds;

        private bool canClick = true;
        private bool gameFinished;
        private bool resultOpened;

        private readonly Random random = new Random();

        public GameForm(int selectedLevel)
        {
            InitializeComponent();

            this.selectedLevel = selectedLevel;

            Text = "Hafıza Kartları";
            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(1100, 820);
            MinimumSize = new Size(1100, 820);
            MaximumSize = new Size(1100, 820);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = cream;
            DoubleBuffered = true;

            LoadBackground();
            CreateInterface();
            CreateTimers();
            StartNewGame();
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
                MessageBox.Show(
                    "Arka plan resmi bulunamadı:\n" +
                    GetImagePath("arkaplan2.png"));
            }
        }

        private void CreateInterface()
        {
            headerPanel = new Panel
            {
                Location = new Point(100, 22),
                Size = new Size(900, 82),
                BackColor = Color.Transparent
            };

            Controls.Add(headerPanel);

            CreateInfoBox(
                "SEVİYE",
                selectedLevel == 1 ? "Kolay" : "Orta",
                15,
                out lblLevel);

            CreateInfoBox(
                "SÜRE",
                "",
                315,
                out lblTime);

            CreateInfoBox(
                "SKOR",
                "0",
                615,
                out lblScore);

            cardPanel = new Panel
            {
                Location = new Point(40, 115),
                Size = new Size(1020, 680),
                BackColor = Color.Transparent
            };

            Controls.Add(cardPanel);
        }

        private void CreateInfoBox(
            string title,
            string value,
            int x,
            out Label valueLabel)
        {
            Panel box = new Panel
            {
                Location = new Point(x, 5),
                Size = new Size(270, 68),
                BackColor = cream
            };

            box.Paint += (s, e) =>
            {
                using GraphicsPath path = CreateRoundedPath(
                    box.ClientRectangle, 18);

                box.Region?.Dispose();
                box.Region = new Region(path);
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(8, 5),
                Size = new Size(254, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            valueLabel = new Label
            {
                Text = value,
                Location = new Point(8, 25),
                Size = new Size(254, 34),
                Font = new Font("Georgia", 14, FontStyle.Bold),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            box.Controls.Add(titleLabel);
            box.Controls.Add(valueLabel);

            headerPanel.Controls.Add(box);
        }

        private GraphicsPath CreateRoundedPath(
            Rectangle rectangle,
            int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(rectangle.X, rectangle.Y,
                diameter, diameter, 180, 90);

            path.AddArc(rectangle.Right - diameter, rectangle.Y,
                diameter, diameter, 270, 90);

            path.AddArc(rectangle.Right - diameter,
                rectangle.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(rectangle.X,
                rectangle.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }

        private void CreateTimers()
        {
            gameTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };

            flipTimer = new System.Windows.Forms.Timer
            {
                Interval = 850
            };

            gameTimer.Tick += GameTimer_Tick;
            flipTimer.Tick += FlipTimer_Tick;
        }

        private void StartNewGame()
        {
            gameTimer.Stop();
            flipTimer.Stop();

            foreach (PictureBox card in cards)
            {
                card.Image?.Dispose();
                card.Dispose();
            }

            cards.Clear();
            cardImages.Clear();
            cardPanel.Controls.Clear();

            firstCard = null;
            secondCard = null;

            canClick = true;
            gameFinished = false;
            resultOpened = false;

            score = 0;
            matchedPairs = 0;
            elapsedSeconds = 0;

            remainingSeconds = selectedLevel == 1 ? 60 : 95;
            totalPairs = selectedLevel == 1 ? 5 : 10;

            lblLevel.Text = selectedLevel == 1 ? "Kolay" : "Orta";
            lblTime.Text = FormatTime(remainingSeconds);
            lblScore.Text = "0";

            PrepareCards();
            CreateCards();

            gameTimer.Start();
        }

        private void PrepareCards()
        {
            string[] level1Images =
            {
                "Level1_Beyin.png",
                "Level1_Ampul.png",
                "Level1_Kitaplar.png",
                "Level1_Kupa.png",
                "Level1_Hedef.png"
            };

            string[] level2Images =
            {
                "Level2_KumSaati.png",
                "Level2_Yapboz.png",
                "Level2_Disliler.png",
                "Level2_Roket.png",
                "Level2_Yildiz.png",
                "Level2_Kalp.png",
                "Level2_Pusula.png",
                "Level2_KontrolListesi.png",
                "Level2_Takvim.png",
                "Level2_Gunes.png"
            };

            string[] selectedImages =
                selectedLevel == 1 ? level1Images : level2Images;

            foreach (string image in selectedImages)
            {
                cardImages.Add(image);
                cardImages.Add(image);
            }

            cardImages = cardImages
                .OrderBy(x => random.Next())
                .ToList();
        }

        private void CreateCards()
        {
            int columns = 5;
            int cardWidth = 125;
            int cardHeight = 145;
            int horizontalGap = 22;
            int verticalGap = 15;

            int rows = (int)Math.Ceiling(
                cardImages.Count / (double)columns);

            int totalWidth =
                columns * cardWidth +
                (columns - 1) * horizontalGap;

            int totalHeight =
                rows * cardHeight +
                (rows - 1) * verticalGap;

            int startX = (cardPanel.Width - totalWidth) / 2;
            int startY = (cardPanel.Height - totalHeight) / 2;

            for (int i = 0; i < cardImages.Count; i++)
            {
                int row = i / columns;
                int column = i % columns;

                PictureBox card = new PictureBox
                {
                    Size = new Size(cardWidth, cardHeight),

                    Location = new Point(
                        startX + column * (cardWidth + horizontalGap),
                        startY + row * (cardHeight + verticalGap)),

                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    Tag = cardImages[i],
                    Image = LoadCardBack()
                };

                card.Click += Card_Click;

                cards.Add(card);
                cardPanel.Controls.Add(card);
            }
        }

        private Image? LoadCardBack()
        {
            return LoadImage("card_back.png");
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (!canClick || gameFinished)
                return;

            if (sender is not PictureBox clickedCard)
                return;

            if (clickedCard == firstCard ||
                clickedCard == secondCard)
                return;

            if (clickedCard.Tag == null)
                return;

            ShowCardImage(clickedCard);

            if (firstCard == null)
            {
                firstCard = clickedCard;
                return;
            }

            secondCard = clickedCard;
            canClick = false;

            if (firstCard.Tag?.ToString() ==
                secondCard.Tag?.ToString())
            {
                matchedPairs++;

                int points = selectedLevel == 1 ? 20 : 10;
                score += points;

                lblScore.Text = score.ToString();

                firstCard.Enabled = false;
                secondCard.Enabled = false;

                firstCard = null;
                secondCard = null;

                canClick = true;

                if (matchedPairs == totalPairs)
                    FinishGame(true);
            }
            else
            {
                flipTimer.Start();
            }
        }

        private void ShowCardImage(PictureBox card)
        {
            string? imageName = card.Tag?.ToString();

            if (string.IsNullOrEmpty(imageName))
                return;

            Image? image = LoadImage(imageName);

            if (image == null)
                return;

            card.Image?.Dispose();
            card.Image = image;
        }

        private void HideCard(PictureBox card)
        {
            card.Image?.Dispose();
            card.Image = LoadCardBack();
        }

        private void FlipTimer_Tick(object? sender, EventArgs e)
        {
            flipTimer.Stop();

            if (firstCard != null)
                HideCard(firstCard);

            if (secondCard != null)
                HideCard(secondCard);

            firstCard = null;
            secondCard = null;

            canClick = true;
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (gameFinished)
                return;

            remainingSeconds--;
            elapsedSeconds++;

            lblTime.Text = FormatTime(remainingSeconds);

            if (remainingSeconds <= 0)
                FinishGame(false);
        }

        private string FormatTime(int seconds)
        {
            int minutes = seconds / 60;
            int remaining = seconds % 60;

            return $"{minutes:00}:{remaining:00}";
        }

        private void FinishGame(bool won)
        {
            if (resultOpened)
                return;

            resultOpened = true;
            gameFinished = true;

            gameTimer.Stop();
            flipTimer.Stop();

            bool saved = SaveResult();

            using (ResultsForm resultsForm = new ResultsForm(
                selectedLevel,
                score,
                elapsedSeconds,
                won,
                saved))
            {
                DialogResult result = resultsForm.ShowDialog(this);

                if (result == DialogResult.Retry)
                {
                    StartNewGame();
                }
                else
                {
                    Close();
                }
            }
        }

        private bool SaveResult()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO GameResults
                        (UserId, Level, Score, Duration, PlayedAt)
                        VALUES
                        (@userId, @level, @score, @duration, @playedAt);";

                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userId",
                            AuthForm.CurrentUserId);

                        command.Parameters.AddWithValue(
                            "@level",
                            selectedLevel == 1 ? "Kolay" : "Orta");

                        command.Parameters.AddWithValue(
                            "@score",
                            score);

                        command.Parameters.AddWithValue(
                            "@duration",
                            elapsedSeconds);

                        command.Parameters.AddWithValue(
                            "@playedAt",
                            DateTime.Now.ToString(
                                "yyyy-MM-dd HH:mm:ss"));

                        command.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer?.Stop();
            flipTimer?.Stop();

            gameTimer?.Dispose();
            flipTimer?.Dispose();

            foreach (PictureBox card in cards)
            {
                card.Image?.Dispose();
            }

            BackgroundImage?.Dispose();

            base.OnFormClosed(e);
        }
    }
}
