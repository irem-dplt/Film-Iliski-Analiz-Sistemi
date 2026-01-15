using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using Newtonsoft.Json;

namespace Film_İlişki_Analiz_Sistemi
{
    public partial class Form1 : Form
    {
        // SQL Server Bağlantısı
        SqlConnection baglanti = new SqlConnection("Server=.;Database=FilmGrafiDB;Integrated Security=True;");

        int secilenFilmId = -1;

        // Çıkış Butonunu kodla tanımlıyoruz
        Button btnCikis = new Button();

        public Form1()
        {
            InitializeComponent();

            // Tasarımı uygulayan fonksiyonu çağırıyoruz
            TasarimiGuzellestir();

            // Çıkış butonunun tıklama olayını bağlıyoruz
            btnCikis.Click += new EventHandler(btnCikis_Click);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // --- 1. ARAMA BUTONU ---
        private void btnAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                MessageBox.Show("Lütfen aranacak bir film adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sorgu = "SELECT id, baslik FROM Filmler WHERE baslik LIKE @aranan";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@aranan", "%" + txtArama.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lstFilmler.DataSource = dt;
                lstFilmler.DisplayMember = "baslik";
                lstFilmler.ValueMember = "id";

                if (dt.Rows.Count == 0)
                    MessageBox.Show("Aradığınız kriterde film bulunamadı.", "Bilgi");

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        // --- 2. LİSTE SEÇİMİ ---
        private void lstFilmler_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstFilmler.SelectedValue == null) return;

            if (lstFilmler.SelectedValue is int || int.TryParse(lstFilmler.SelectedValue.ToString(), out secilenFilmId))
            {
                if (lstFilmler.SelectedValue is int) secilenFilmId = (int)lstFilmler.SelectedValue;
                FilmDetaylariniGetir(secilenFilmId);
            }
        }

        // --- 3. JSON BUTONU ---
        private void btnJsonOlustur_Click_1(object sender, EventArgs e)
        {
            if (secilenFilmId == -1)
            {
                MessageBox.Show("Lütfen önce listeden bir film seçin!", "Uyarı");
                return;
            }

            try
            {
                var graphData = new { nodes = new List<object>(), links = new List<object>() };

                graphData.nodes.Add(new { id = "f" + secilenFilmId, label = "Movie", title = lblFilmAdi.Text });

                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sorgu = @"SELECT k.id, k.ad_soyad, i.rol_tipi FROM Film_Kisi_Iliski i JOIN Kisiler k ON i.kisi_id = k.id WHERE i.film_id = @id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", secilenFilmId);
                SqlDataReader oku = komut.ExecuteReader();

                while (oku.Read())
                {
                    string kisiId = "k" + oku["id"].ToString();
                    string isim = oku["ad_soyad"].ToString();
                    string rol = oku["rol_tipi"].ToString();

                    string jsonRol = (rol == "OYUNCU") ? "ACTED_IN" : "DIRECTED";

                    graphData.nodes.Add(new { id = kisiId, label = "Person", name = isim });
                    graphData.links.Add(new { source = kisiId, target = "f" + secilenFilmId, type = jsonRol });
                }
                oku.Close();
                baglanti.Close();

                string klasorYolu = Path.Combine(Application.StartupPath, "exports");
                if (!Directory.Exists(klasorYolu))
                {
                    Directory.CreateDirectory(klasorYolu);
                }

                string jsonString = JsonConvert.SerializeObject(graphData, Formatting.Indented);
                string tamYol = Path.Combine(klasorYolu, "graph.json");
                File.WriteAllText(tamYol, jsonString);

                MessageBox.Show("✅ Graph JSON Başarıyla Oluşturuldu!\n\nKlasör: exports\nDosya: " + tamYol, "Başarılı");
            }
            catch (Exception hata)
            {
                MessageBox.Show("JSON Hatası: " + hata.Message);
            }
        }

        // --- 4. ÇIKIŞ BUTONU ---
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- YARDIMCI FONKSİYONLAR ---
        private void FilmDetaylariniGetir(int id)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand komutFilm = new SqlCommand("SELECT * FROM Filmler WHERE id=@id", baglanti);
                komutFilm.Parameters.AddWithValue("@id", id);
                SqlDataReader oku = komutFilm.ExecuteReader();
                if (oku.Read())
                {
                    lblFilmAdi.Text = oku["baslik"].ToString();
                    lblYil.Text = "Vizyon Yılı: " + oku["vizyon_yili"].ToString();
                    lblSlogan.Text = oku["slogan"].ToString();
                }
                oku.Close();

                string sorguIliski = @"SELECT k.ad_soyad, i.rol_tipi FROM Film_Kisi_Iliski i JOIN Kisiler k ON i.kisi_id = k.id WHERE i.film_id = @id";
                SqlCommand komutIliski = new SqlCommand(sorguIliski, baglanti);
                komutIliski.Parameters.AddWithValue("@id", id);
                SqlDataReader okuIliski = komutIliski.ExecuteReader();

                lstOyuncular.Items.Clear();
                lstYonetmenler.Items.Clear();

                while (okuIliski.Read())
                {
                    string isim = okuIliski["ad_soyad"].ToString();
                    string rol = okuIliski["rol_tipi"].ToString();

                    if (rol == "OYUNCU") lstOyuncular.Items.Add("• " + isim);
                    else if (rol == "YONETMEN") lstYonetmenler.Items.Add("• " + isim);
                }
                okuIliski.Close();
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Detay Hatası: " + hata.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        // --- TASARIM KODLARI ---
        private void TasarimiGuzellestir()
        {
            this.Text = "Film İlişki Analiz Sistemi - v1.0";
            this.Size = new Size(1000, 650);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            System.Drawing.Font baslikFont = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold);
            System.Drawing.Font altBaslikFont = new System.Drawing.Font("Segoe UI", 12, FontStyle.Italic);
            System.Drawing.Font normalFont = new System.Drawing.Font("Segoe UI", 10, FontStyle.Regular);
            System.Drawing.Font listeBaslikFont = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold); // Yeni Font

            // Arama
            txtArama.Location = new Point(20, 30);
            txtArama.Size = new Size(200, 30);
            txtArama.Font = normalFont;
            txtArama.BackColor = Color.FromArgb(50, 50, 60);
            txtArama.ForeColor = Color.White;
            txtArama.BorderStyle = BorderStyle.FixedSingle;

            btnAra.Text = "🔍 FİLM ARA";
            btnAra.Location = new Point(230, 28);
            btnAra.Size = new Size(120, 32);
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.FlatAppearance.BorderSize = 0;
            btnAra.BackColor = Color.FromArgb(255, 165, 0);
            btnAra.ForeColor = Color.Black;
            btnAra.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            btnAra.Cursor = Cursors.Hand;

            // Liste
            lstFilmler.Location = new Point(20, 80);
            lstFilmler.Size = new Size(330, 500);
            lstFilmler.BackColor = Color.FromArgb(40, 40, 50);
            lstFilmler.ForeColor = Color.WhiteSmoke;
            lstFilmler.Font = normalFont;
            lstFilmler.BorderStyle = BorderStyle.None;

            // Detaylar
            lblFilmAdi.Text = "Lütfen Bir Film Seçin...";
            lblFilmAdi.Location = new Point(380, 30);
            lblFilmAdi.AutoSize = true;
            lblFilmAdi.Font = baslikFont;
            lblFilmAdi.ForeColor = Color.FromArgb(255, 215, 0);

            lblYil.Text = "";
            lblYil.Location = new Point(380, 70);
            lblYil.AutoSize = true;
            lblYil.Font = new System.Drawing.Font("Segoe UI", 12, FontStyle.Bold);
            lblYil.ForeColor = Color.LightGray;

            lblSlogan.Text = "";
            lblSlogan.Location = new Point(380, 100);
            lblSlogan.Size = new Size(580, 50);
            lblSlogan.Font = altBaslikFont;
            lblSlogan.ForeColor = Color.Gray;

            // --- YENİ EKLENEN BAŞLIKLAR ---

            // Yönetmen Başlığı
            Label lblYonetmenBaslik = new Label();
            lblYonetmenBaslik.Text = "YÖNETMEN";
            lblYonetmenBaslik.Location = new Point(380, 155); // Listenin biraz üstü
            lblYonetmenBaslik.AutoSize = true;
            lblYonetmenBaslik.Font = listeBaslikFont;
            lblYonetmenBaslik.ForeColor = Color.FromArgb(255, 165, 0); // Turuncu
            this.Controls.Add(lblYonetmenBaslik);

            // Oyuncular Başlığı
            Label lblOyuncuBaslik = new Label();
            lblOyuncuBaslik.Text = "OYUNCULAR";
            lblOyuncuBaslik.Location = new Point(660, 155); // Listenin biraz üstü
            lblOyuncuBaslik.AutoSize = true;
            lblOyuncuBaslik.Font = listeBaslikFont;
            lblOyuncuBaslik.ForeColor = Color.FromArgb(255, 165, 0); // Turuncu
            this.Controls.Add(lblOyuncuBaslik);

            // --- LİSTELER ---

            lstYonetmenler.Location = new Point(380, 180);
            lstYonetmenler.Size = new Size(250, 300);
            lstYonetmenler.BackColor = Color.FromArgb(45, 45, 55);
            lstYonetmenler.ForeColor = Color.White;
            lstYonetmenler.BorderStyle = BorderStyle.None;
            lstYonetmenler.Font = normalFont;

            lstOyuncular.Location = new Point(660, 180);
            lstOyuncular.Size = new Size(250, 300);
            lstOyuncular.BackColor = Color.FromArgb(45, 45, 55);
            lstOyuncular.ForeColor = Color.White;
            lstOyuncular.BorderStyle = BorderStyle.None;
            lstOyuncular.Font = normalFont;

            // JSON Butonu
            btnJsonOlustur.Text = "💾 GRAPH JSON OLUŞTUR";
            btnJsonOlustur.Location = new Point(660, 500);
            btnJsonOlustur.Size = new Size(250, 50);
            btnJsonOlustur.FlatStyle = FlatStyle.Flat;
            btnJsonOlustur.FlatAppearance.BorderSize = 0;
            btnJsonOlustur.BackColor = Color.FromArgb(46, 204, 113);
            btnJsonOlustur.ForeColor = Color.White;
            btnJsonOlustur.Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold);
            btnJsonOlustur.Cursor = Cursors.Hand;

            // ÇIKIŞ BUTONU
            btnCikis.Text = "X ÇIKIŞ";
            btnCikis.Location = new Point(880, 10);
            btnCikis.Size = new Size(80, 30);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.BackColor = Color.FromArgb(231, 76, 60);
            btnCikis.ForeColor = Color.White;
            btnCikis.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            btnCikis.Cursor = Cursors.Hand;
            this.Controls.Add(btnCikis);
        }
    }
}