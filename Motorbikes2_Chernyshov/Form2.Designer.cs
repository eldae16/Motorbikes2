namespace Motorbikes2_Chernyshov
{
    partial class FormAddUPDMB
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBoxPictures = new System.Windows.Forms.PictureBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            this.labelModel = new System.Windows.Forms.Label();
            this.labelBrand = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelHorsepower = new System.Windows.Forms.Label();
            this.labelMileage = new System.Windows.Forms.Label();
            this.textBoxModel = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxHorsepower = new System.Windows.Forms.TextBox();
            this.textBoxMileage = new System.Windows.Forms.TextBox();
            this.comboBoxBrand = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPictures)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxPictures
            // 
            this.pictureBoxPictures.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pictureBoxPictures.Location = new System.Drawing.Point(482, 136);
            this.pictureBoxPictures.Name = "pictureBoxPictures";
            this.pictureBoxPictures.Size = new System.Drawing.Size(262, 187);
            this.pictureBoxPictures.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxPictures.TabIndex = 0;
            this.pictureBoxPictures.TabStop = false;
            this.pictureBoxPictures.Click += new System.EventHandler(this.pictureBoxPicturesClick);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(579, 361);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd.TabIndex = 1;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonBack
            // 
            this.buttonBack.Location = new System.Drawing.Point(46, 39);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(75, 23);
            this.buttonBack.TabIndex = 2;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // labelModel
            // 
            this.labelModel.AutoSize = true;
            this.labelModel.Location = new System.Drawing.Point(43, 136);
            this.labelModel.Name = "labelModel";
            this.labelModel.Size = new System.Drawing.Size(46, 13);
            this.labelModel.TabIndex = 3;
            this.labelModel.Text = "Модель";
            // 
            // labelBrand
            // 
            this.labelBrand.AutoSize = true;
            this.labelBrand.Location = new System.Drawing.Point(43, 210);
            this.labelBrand.Name = "labelBrand";
            this.labelBrand.Size = new System.Drawing.Size(40, 13);
            this.labelBrand.TabIndex = 4;
            this.labelBrand.Text = "Марка";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(43, 276);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(33, 13);
            this.labelPrice.TabIndex = 5;
            this.labelPrice.Text = "Цена";
            // 
            // labelHorsepower
            // 
            this.labelHorsepower.AutoSize = true;
            this.labelHorsepower.Location = new System.Drawing.Point(43, 337);
            this.labelHorsepower.Name = "labelHorsepower";
            this.labelHorsepower.Size = new System.Drawing.Size(27, 13);
            this.labelHorsepower.TabIndex = 6;
            this.labelHorsepower.Text = "Л/С";
            // 
            // labelMileage
            // 
            this.labelMileage.AutoSize = true;
            this.labelMileage.Location = new System.Drawing.Point(43, 394);
            this.labelMileage.Name = "labelMileage";
            this.labelMileage.Size = new System.Drawing.Size(44, 13);
            this.labelMileage.TabIndex = 7;
            this.labelMileage.Text = "Пробег";
            // 
            // textBoxModel
            // 
            this.textBoxModel.Location = new System.Drawing.Point(133, 136);
            this.textBoxModel.Name = "textBoxModel";
            this.textBoxModel.Size = new System.Drawing.Size(296, 20);
            this.textBoxModel.TabIndex = 8;
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(133, 269);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(296, 20);
            this.textBoxPrice.TabIndex = 10;
            this.textBoxPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.keyPressPrice);
            // 
            // textBoxHorsepower
            // 
            this.textBoxHorsepower.Location = new System.Drawing.Point(133, 330);
            this.textBoxHorsepower.Name = "textBoxHorsepower";
            this.textBoxHorsepower.Size = new System.Drawing.Size(296, 20);
            this.textBoxHorsepower.TabIndex = 11;
            this.textBoxHorsepower.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.keyPressHorsepower);
            // 
            // textBoxMileage
            // 
            this.textBoxMileage.Location = new System.Drawing.Point(133, 391);
            this.textBoxMileage.Name = "textBoxMileage";
            this.textBoxMileage.Size = new System.Drawing.Size(296, 20);
            this.textBoxMileage.TabIndex = 12;
            this.textBoxMileage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.keyPressMileage);
            // 
            // comboBoxBrand
            // 
            this.comboBoxBrand.FormattingEnabled = true;
            this.comboBoxBrand.Location = new System.Drawing.Point(133, 207);
            this.comboBoxBrand.Name = "comboBoxBrand";
            this.comboBoxBrand.Size = new System.Drawing.Size(296, 21);
            this.comboBoxBrand.TabIndex = 13;
            // 
            // FormAddUPDMB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBoxBrand);
            this.Controls.Add(this.textBoxMileage);
            this.Controls.Add(this.textBoxHorsepower);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(this.textBoxModel);
            this.Controls.Add(this.labelMileage);
            this.Controls.Add(this.labelHorsepower);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.labelBrand);
            this.Controls.Add(this.labelModel);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.pictureBoxPictures);
            this.Name = "FormAddUPDMB";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.formAddUPDMBLoad);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPictures)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPictures;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Label labelModel;
        private System.Windows.Forms.Label labelBrand;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelHorsepower;
        private System.Windows.Forms.Label labelMileage;
        private System.Windows.Forms.TextBox textBoxModel;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxHorsepower;
        private System.Windows.Forms.TextBox textBoxMileage;
        private System.Windows.Forms.ComboBox comboBoxBrand;
    }
}