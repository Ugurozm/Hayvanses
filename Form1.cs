using HayvanSesleri;
using odev2;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace odev2
{
    public partial class Form1 : Form
    {
        
        private List<Hayvan> hayvanListesi = new List<Hayvan>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbHayvanTuru.Items.Add("Köpek");
            cmbHayvanTuru.Items.Add("Ördek");
            cmbHayvanTuru.SelectedIndex = 0;
        }

        private void btnHayvanEkle_Click(object sender, EventArgs e)
        {
            string ad = txtHayvanAdi.Text.Trim();
            if (string.IsNullOrEmpty(ad))
            {
                MessageBox.Show("Lütfen hayvana bir isim verin.", "Uyarı");
                return;
            }

            Hayvan yeniHayvan = null;

            if (cmbHayvanTuru.SelectedItem.ToString() == "Köpek")
            {
                yeniHayvan = new Kopek(ad);
            }
            else if (cmbHayvanTuru.SelectedItem.ToString() == "Ördek")
            {
                yeniHayvan = new Ordek(ad);
            }

            hayvanListesi.Add(yeniHayvan);
            lstHayvanlar.Items.Add($"{yeniHayvan.Ad} ({yeniHayvan.Tur})");

           
            lstLoglar.Items.Add(yeniHayvan.SesKaydet());
            txtHayvanAdi.Clear();
        }

        private void btnSesCikar_Click(object sender, EventArgs e)
        {
            int seciliIndex = lstHayvanlar.SelectedIndex;
            if (seciliIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir hayvan seçin.");
                return;
            }

            
            Hayvan seciliHayvan = hayvanListesi[seciliIndex];
            string sesMesaji = seciliHayvan.SesCikar();
            lstLoglar.Items.Add(sesMesaji);
        }

        private void btnTumunuCal_Click(object sender, EventArgs e)
        {
            if (hayvanListesi.Count == 0)
            {
                MessageBox.Show("Sistemde kayıtlı hayvan bulunmuyor.");
                return;
            }

            lstLoglar.Items.Add("--- Tüm Hayvanlar Ses Çıkarıyor ---");
            foreach (Hayvan hayvan in hayvanListesi)
            {
                lstLoglar.Items.Add(hayvan.SesCikar());
            }
        }
    }
}