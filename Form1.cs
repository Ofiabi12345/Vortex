using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;

namespace VortexHub
{
    public partial class Form1 : Form
    {
        // Renk Paleti
        Color vDark = Color.FromArgb(23, 26, 33);
        Color vPanel = Color.FromArgb(27, 40, 56);
        Color vBlue = Color.FromArgb(102, 192, 244);
        Color vGreen = Color.FromArgb(144, 186, 60);

        string userFile = Application.StartupPath + "\\user.vortex";
        string currentUserName = "Yeni Aga";

        // Pencereyi sürüklemek için gerekli kod
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public Form1()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            // Form Ayarları
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = vDark;
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Üst Bar (Sürükleme Alanı)
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.FromArgb(15, 15, 15) };
            pnlTop.MouseDown += (s, e) => { ReleaseCapture(); SendMessage(this.Handle, 0xA1, 0x2, 0); };
            
            Label lblTitle = new Label { Text = "VORTEX HUB", ForeColor = vBlue, Font = new Font("Segoe UI", 12, FontStyle.Bold), Left = 15, Top = 10, AutoSize = true };
            Button btnClose = new Button { Text = "X", FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Width = 40, Height = 40, Dock = DockStyle.Right, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnClose);
            this.Controls.Add(pnlTop);

            // Sol Menü (Kütüphane)
            Panel pnlSide = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = vPanel };
            Label lblLibrary = new Label { Text = "KÜTÜPHANE", ForeColor = Color.Gray, Font = new Font("Segoe UI", 9), Left = 20, Top = 60, AutoSize = true };
            
            // Örnek Oyun Butonu
            Button btnCS = new Button { Text = "  Counter-Strike 1.6", FlatStyle = FlatStyle.Flat, ForeColor = Color.Silver, Font = new Font("Segoe UI", 10), Width = 220, Height = 40, Top = 90, TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand };
            btnCS.FlatAppearance.BorderSize = 0;
            
            pnlSide.Controls.Add(lblLibrary);
            pnlSide.Controls.Add(btnCS);
            this.Controls.Add(pnlSide);

            // Sağ Panel (Arkadaşlar)
            Panel pnlFriends = new Panel { Dock = DockStyle.Right, Width = 200, BackColor = Color.FromArgb(20, 24, 30) };
            Label lblFriendsTitle = new Label { Text = "ARKADAŞLAR", ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold), Left = 10, Top = 60, AutoSize = true };
            pnlFriends.Controls.Add(lblFriendsTitle);
            this.Controls.Add(pnlFriends);

            // Orta Alan (Oyun Detay)
            Panel pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = vDark };
            Button btnPlay = new Button { Text = "OYNA", BackColor = vGreen, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 16, FontStyle.Bold), Width = 200, Height = 60, Left = 50, Bottom = 50, Cursor = Cursors.Hand };
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Click += (s, e) => StartGame("Counter-Strike 1.6");

            pnlMain.Controls.Add(btnPlay);
            this.Controls.Add(pnlMain);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(userFile))
            {
                // Microsoft.VisualBasic referansı gereklidir
                string name = Microsoft.VisualBasic.Interaction.InputBox("Vortex Hub'a Hoş Geldin!\nKullanıcı Adını Gir:", "Hesap Oluştur", "Yeni_Aga");
                if (string.IsNullOrEmpty(name)) name = "Aga_" + new Random().Next(100, 999);
                File.WriteAllText(userFile, name);
            }
            currentUserName = File.ReadAllText(userFile);
            UpdateStatus(currentUserName, "Çevrimiçi");
        }

        private void StartGame(string gameName)
        {
            MessageBox.Show(gameName + " Başlatılıyor...", "Vortex Engine");
            UpdateStatus(currentUserName, gameName);
        }

        private void UpdateStatus(string user, string status)
        {
            // Burası bir sonraki adımda GitHub JSON'una veri "kazıyacak"
            Console.WriteLine($"{user} şu an şurada: {status}");
        }
    }
}