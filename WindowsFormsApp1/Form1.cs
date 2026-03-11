using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // Değişkenlerim
        int parantezSol = 0;
        int parantezSag = 0;
        //Fonksiyonlarım
        private void SayiYazdir(int sayi)
        {
            if (islem.Text != "0" && islem.Text[islem.Text.Length - 1] != ')')
            {
                islem.Text += sayi.ToString();
            }
            else if (islem.Text == "0" && sayi != 0)
            {
                islem.Text = sayi.ToString();
            }

        }
        private bool Sayi_ile_Bitiyormu()
        {
            bool sonuc = false;
            string rakamlar = "0123456789";
            for (int i = 0; i < rakamlar.Length; i++)
            {
                if (islem.Text[islem.Text.Length - 1] == rakamlar[i])
                {
                    sonuc = true;
                }
            }
            return sonuc;
        }
        private bool IslemYapilabilirmi()
        {
            bool sonuc = false;
            if (Sayi_ile_Bitiyormu() || islem.Text[islem.Text.Length - 1] == ')')
                sonuc = true;
            return sonuc;
        }
        private void btn_temizle_Click(object sender, EventArgs e)
        {
            islem.Text = "0";
            parantezSag = 0;
            parantezSol = 0;
        }

        // Sayilar
        private void btn_0_Click(object sender, EventArgs e)
        {
            SayiYazdir(0);
            
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            SayiYazdir(1);
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            SayiYazdir(2);   
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            SayiYazdir(3);
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            SayiYazdir(4);
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            SayiYazdir(5);
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            SayiYazdir(6);
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            SayiYazdir(7);
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            SayiYazdir(8);
        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            SayiYazdir(9);
        }

        private void btn_parantezSag_Click(object sender, EventArgs e)
        {
            if (parantezSol > parantezSag)
            {
                parantezSag++;
                islem.Text += ")";
            }
        }

        private void btn_parantezSol_Click(object sender, EventArgs e)
        {
            
            if (islem.Text == "0")
            {
                islem.Text = "(";
                parantezSol++;

            }
                
            else
            {
                bool durum = false;
                string durumlar = "+-*/(";
                for(int i = 0;i < durumlar.Length; i++)
                {
                    if (islem.Text[islem.Text.Length - 1 ] == durumlar[i])
                    {
                        durum = true;
                    }
                }
                if (durum)
                {
                    islem.Text += "(";
                    parantezSol++;
                } 
                    
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (islem.Text != "0")
            {
                if (islem.Text.Length == 1)
                {
                    if (islem.Text == "(")
                        parantezSol = 0;
                    islem.Text = "0";
                }
                else
                {
                    if (islem.Text[islem.Text.Length -1] == '(')
                        parantezSol -= 1;
                    if (islem.Text[islem.Text.Length -1] == ')')
                        parantezSag -= 1;
                    islem.Text= islem.Text.Remove(islem.Text.Length - 1);
                }                
            }
        }

        private void btn_topla_Click(object sender, EventArgs e)
        {
            if (IslemYapilabilirmi())
            {
                islem.Text+= "+";
            }
        }

        private void btn_carp_Click(object sender, EventArgs e)
        {
            if (IslemYapilabilirmi())
            {
                islem.Text += "*";
            }
        }

        private void btn_bol_Click(object sender, EventArgs e)
        {
            if (IslemYapilabilirmi())
            {
                islem.Text += "/";
            }
        }

        private void btn_cikart_Click(object sender, EventArgs e)
        {
            if (IslemYapilabilirmi() || islem.Text[islem.Text.Length - 1] == '(')
            {
                islem.Text += "-";
            }
        }

        private void btn_virgul_Click(object sender, EventArgs e)
        {
            bool durum = false;
            if (Sayi_ile_Bitiyormu())
            {
                durum = true;
            }
            string islemler = "+-*/";
            for (int i = 0; i < islem.Text.Length; i++) {
                if (islem.Text[i] == ',')
                {
                    durum = false;
                }
                if (Sayi_ile_Bitiyormu())
                {
                    for (int j = 0; j < islemler.Length; j++)
                    {
                        if (islem.Text[i] == islemler[j])
                        {
                            durum = true;
                        }
                    }
                }                                  
            }
            if (durum)
            {
                islem.Text += ",";
            }
        }

        private void btn_esit_Click(object sender, EventArgs e)
        {
            try
            {               
                DataTable dt = new DataTable();
                string hesaplanacakIfade = islem.Text.Replace(',', '.');
                var sonuc = dt.Compute(hesaplanacakIfade, "");
                islem.Text = sonuc.ToString();
                parantezSol = 0;
                parantezSag = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Hatalı işlem! Lütfen girdiğiniz ifadeyi kontrol edin.");              
            }
        }
    }
}