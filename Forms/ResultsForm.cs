
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HafizaKartlari1
{
    public partial class ResultsForm : Form
    {
        private readonly Color burgundy = Color.FromArgb(105, 24, 48);
        private readonly Color cream = Color.FromArgb(255, 242, 224);
        private readonly Color darkText = Color.FromArgb(75, 35, 45);

        public ResultsForm(
            int level,
            int score,
            int duration,
            bool won,
            bool saved)
        {
            InitializeComponent();

            Text = "Oyun Sonucu";
            ClientSize = new Size(520, 430);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = cream;

            CreateInterface(level, score, duration, won, saved);
        }

        private void CreateInterface(
            int level,
            int score,
            int duration,
            bool won,
            bool saved)
        {
            Label title = new Label
            {
                Text = won ? "TEBRİKLER!" : "OYUN TAMAMLANDI",
                Location = new Point(20, 30),
                Size = new Size(480, 55),
                Font = new Font("Georgia", 23, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(title);

            Label message = new Label
            {
                Text = won
                    ? "Bütün kartları başarıyla eşleştirdin!"
                    : "Süren doldu. Bir sonraki oyunda tekrar dene!",
                Location = new Point(25, 95),
                Size = new Size(470, 40),
                Font = new Font("Segoe UI", 10),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(message);

            Panel resultPanel = new Panel
            {
                Location = new Point(55, 155),
                Size = new Size(410, 145),
                BackColor = Color.FromArgb(255, 249, 240)
            };

            Controls.Add(resultPanel);

            AddResultLine(resultPanel, "Seviye", "Seviye " + level, 12);
            AddResultLine(resultPanel, "Toplam Puan", score.ToString(), 52);
            AddResultLine(
                resultPanel,
                "Geçen Süre",
                FormatDuration(duration),
                92);

            Label saveStatus = new Label
            {
                Text = saved
                    ? "Oyun sonucunuz kaydedildi."
                    : "Oyun sonucu kaydedilemedi.",
                Location = new Point(20, 310),
                Size = new Size(480, 28),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = saved ? Color.DarkGreen : Color.DarkRed,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(saveStatus);

            Button retryButton = CreateButton(
                "Tekrar Oyna", 65, 355);

            retryButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            Controls.Add(retryButton);

            Button menuButton = CreateButton(
                "Ana Menü", 285, 355);

            menuButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(menuButton);
        }

        private void AddResultLine(
            Panel parent,
            string title,
            string value,
            int y)
        {
            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(25, y),
                Size = new Size(160, 32),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = burgundy,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label valueLabel = new Label
            {
                Text = value,
                Location = new Point(190, y),
                Size = new Size(190, 32),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = darkText,
                TextAlign = ContentAlignment.MiddleRight
            };

            parent.Controls.Add(titleLabel);
            parent.Controls.Add(valueLabel);
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(170, 45),
                BackColor = burgundy,
                ForeColor = cream,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private string FormatDuration(int seconds)
        {
            return string.Format(
                "{0:D2}:{1:D2}",
                seconds / 60,
                seconds % 60);
        }
    }
}
