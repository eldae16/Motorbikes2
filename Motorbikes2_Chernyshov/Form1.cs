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
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }

        public static ModelDB DB = new ModelDB();

        private void FormLoad(object sender, EventArgs e)
        {
            motorbikeBindingSource.DataSource = DB.Motorbike.ToList();

            if (DB.Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridMotorbikes.CurrentRow.Cells[0].Value;
            pictureBoxShow.Image = Image.FromFile($@"Pictures\{DB.Motorbike.Find(ID).picture}");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddUPDMB form = new FormAddUPDMB();
            this.Visible = false;
            form.Show();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if(DB.Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутсвуют!");
                return;
            }

            Motorbike CurrentMoto = DB.Motorbike.Find((int)dataGridMotorbikes.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show(
                $@"Вы действительно хотите удалить объект с ID - {CurrentMoto.id}",
                "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Motorbike.Remove(CurrentMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurrentMoto.picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    motorbikeBindingSource.DataSource = DB.Motorbike.ToList();
                    pictureBoxShow.Image = null;
                }
            }
        }

        private void DataGridViewClick(object sender, EventArgs e)
        {
            if (DB.Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridMotorbikes.CurrentRow.Cells[0].Value;
            pictureBoxShow.Image = Image.FromFile($@"Pictures\{DB.Motorbike.Find(ID).picture}");
        }
    }
}
