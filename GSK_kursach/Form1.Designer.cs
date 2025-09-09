
namespace GSK_kursach
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_clear = new System.Windows.Forms.Button();
            this.button_color = new System.Windows.Forms.Button();
            this.transformations = new System.Windows.Forms.ComboBox();
            this.tmo = new System.Windows.Forms.ComboBox();
            this.figure = new System.Windows.Forms.ComboBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.help = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.BackColor = System.Drawing.SystemColors.Window;
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox.MaximumSize = new System.Drawing.Size(750000, 812500);
            this.pictureBox.MinimumSize = new System.Drawing.Size(7500, 8125);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(7500, 8125);
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDown);
            this.pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseMove);
            this.pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseUp);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.button_clear);
            this.panel1.Controls.Add(this.button_color);
            this.panel1.Controls.Add(this.transformations);
            this.panel1.Controls.Add(this.tmo);
            this.panel1.Controls.Add(this.figure);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(696, 67);
            this.panel1.TabIndex = 1;
            // 
            // button_clear
            // 
            this.button_clear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_clear.Location = new System.Drawing.Point(591, 11);
            this.button_clear.Margin = new System.Windows.Forms.Padding(2);
            this.button_clear.Name = "button_clear";
            this.button_clear.Size = new System.Drawing.Size(88, 27);
            this.button_clear.TabIndex = 4;
            this.button_clear.Text = "Очистить";
            this.button_clear.UseVisualStyleBackColor = true;
            this.button_clear.Click += new System.EventHandler(this.button_clear_Click);
            // 
            // button_color
            // 
            this.button_color.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_color.BackColor = System.Drawing.SystemColors.ControlText;
            this.button_color.ForeColor = System.Drawing.SystemColors.Window;
            this.button_color.Location = new System.Drawing.Point(467, 11);
            this.button_color.Margin = new System.Windows.Forms.Padding(2);
            this.button_color.Name = "button_color";
            this.button_color.Size = new System.Drawing.Size(91, 27);
            this.button_color.TabIndex = 3;
            this.button_color.Text = "Цвет";
            this.button_color.UseVisualStyleBackColor = false;
            this.button_color.Click += new System.EventHandler(this.button_color_Click);
            // 
            // transformations
            // 
            this.transformations.FormattingEnabled = true;
            this.transformations.Items.AddRange(new object[] {
            "Поворот вокруг заданного центра на произвольный угол",
            "Пропорциональное масштабирование относ. центра фигуры",
            "Зеркальное отражение относ. горизонтальной прямой",
            "Плоскопараллельное перемещение",
            "Удаление фигуры"});
            this.transformations.Location = new System.Drawing.Point(10, 35);
            this.transformations.Margin = new System.Windows.Forms.Padding(2);
            this.transformations.Name = "transformations";
            this.transformations.Size = new System.Drawing.Size(316, 21);
            this.transformations.TabIndex = 2;
            this.transformations.Text = "Геометрические преобразования";
            this.transformations.SelectedIndexChanged += new System.EventHandler(this.transformations_SelectedIndexChanged);
            // 
            // tmo
            // 
            this.tmo.FormattingEnabled = true;
            this.tmo.Items.AddRange(new object[] {
            "Симетрическая разность",
            "Разность фигур"});
            this.tmo.Location = new System.Drawing.Point(157, 10);
            this.tmo.Margin = new System.Windows.Forms.Padding(2);
            this.tmo.Name = "tmo";
            this.tmo.Size = new System.Drawing.Size(169, 21);
            this.tmo.TabIndex = 1;
            this.tmo.Text = "ТМО";
            this.tmo.SelectedIndexChanged += new System.EventHandler(this.tmo_SelectedIndexChanged);
            // 
            // figure
            // 
            this.figure.FormattingEnabled = true;
            this.figure.Items.AddRange(new object[] {
            "Кубический сплайн",
            "Параллелограмм",
            "Стрелка 1",
            "Отрезок"});
            this.figure.Location = new System.Drawing.Point(10, 11);
            this.figure.Margin = new System.Windows.Forms.Padding(2);
            this.figure.Name = "figure";
            this.figure.Size = new System.Drawing.Size(144, 21);
            this.figure.TabIndex = 0;
            this.figure.Text = "Фигуры";
            this.figure.SelectedIndexChanged += new System.EventHandler(this.figure_SelectedIndexChanged);
            // 
            // help
            // 
            this.help.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.help.AutoSize = true;
            this.help.BackColor = System.Drawing.SystemColors.Window;
            this.help.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.help.Location = new System.Drawing.Point(9, 373);
            this.help.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.help.MaximumSize = new System.Drawing.Size(600, 0);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(0, 17);
            this.help.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(696, 436);
            this.Controls.Add(this.help);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button_clear;
        private System.Windows.Forms.Button button_color;
        private System.Windows.Forms.ComboBox transformations;
        private System.Windows.Forms.ComboBox tmo;
        private System.Windows.Forms.ComboBox figure;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label help;
    }
}

