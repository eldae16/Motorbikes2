using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Motorbikes2_Chernyshov.ModelEF;

namespace Motorbikes2_Chernyshov
{
    public partial class FormAddUPDMB : Form
    {
        public FormAddUPDMB()
        {
            InitializeComponent();
        }


        private int FLpus1()
        {
            int max = 0;
            foreach (Motorbike TB in vsMotorbike)
                if (max < TB.id) max = TB.id;
            return ++max;
        }

        private string Pic_Name;
        private List<Motorbike> vsMotorbike = FormShowMot.DB.Motorbike.ToList();
       


        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBoxBrand.Text) || String.IsNullOrEmpty(textBoxModel.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }

            try
            {
                Convert.ToInt32(textBoxMileage.Text);
                Convert.ToInt32(textBoxHorsepower.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробег могут быть только целочисленные данные");
                return;
            }

            try
            {
                Convert.ToSingle(textBoxPrice.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена могут быть только числа с плавающей точкой");
                return;
            }

            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("невозможно найти файл!");
                return;
            } 

            Motorbike NMotorbike = new Motorbike();

            NMotorbike.id = FLpus1();
            NMotorbike.brand = comboBoxBrand.Text;
            NMotorbike.model = textBoxModel.Text;
            NMotorbike.price = Convert.ToInt32(textBoxPrice.Text);
            NMotorbike.mileage = Convert.ToInt32(textBoxMileage.Text);
            NMotorbike.picture = $@"{FLpus1()}{Path.GetExtension(Pic_Name)}";

            File.Copy(Pic_Name, $@"Pictures\{FLpus1()}{Path.GetExtension(Pic_Name)}");

            try
            {
                FormShowMot.DB.Motorbike.Add(NMotorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Данныу успешно добавлены!");
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void pictureBoxPicturesClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if(DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName;
                pictureBoxPictures.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void keyPressPrice(object sender, KeyPressEventArgs e)
        {
            if(!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',') e.Handled = true;
        }

        private void keyPressHorsepower(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46) e.Handled = true;
        }

        private void keyPressMileage(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46) e.Handled = true;
        }

        private void formAddUPDMBLoad(object sender, EventArgs e)
        {
            List<string> dictBrand = new List<string>();
            foreach (Motorbike TB in vsMotorbike)
                dictBrand.Add(TB.brand);
            dictBrand = dictBrand.Distinct().ToList();
            comboBoxBrand.DataSource = dictBrand;
        }
    }
}
