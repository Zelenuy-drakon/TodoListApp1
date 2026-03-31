namespace TodoListApp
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
            components = new System.ComponentModel.Container();
            dgvTasks = new DataGridView();
            tasksBindingSource = new BindingSource(components);
            panel1 = new Panel();
            label1 = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnSaveChanges = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            cmbCategory = new ComboBox();
            txtTitle = new TextBox();
            groupBox1 = new GroupBox();
            rbLow = new RadioButton();
            rbMedium = new RadioButton();
            rbHigh = new RadioButton();
            groupBox2 = new GroupBox();
            rbNotCompleted = new RadioButton();
            rbCompleted = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tasksBindingSource).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTasks.AutoGenerateColumns = false;
            dgvTasks.BackgroundColor = Color.LightGreen;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.DataSource = tasksBindingSource;
            dgvTasks.Location = new Point(-1, -5);
            dgvTasks.Margin = new Padding(4, 3, 4, 3);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.Size = new Size(649, 524);
            dgvTasks.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnSaveChanges);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(txtTitle);
            panel1.Location = new Point(644, -5);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(289, 524);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 15);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 8;
            label1.Text = "Введите название:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.GreenYellow;
            btnClear.Font = new Font("Microsoft Sans Serif", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnClear.Location = new Point(227, 340);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(62, 164);
            btnClear.TabIndex = 7;
            btnClear.Text = "Очистить\r\nПоля\r\n";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.GreenYellow;
            btnDelete.Location = new Point(0, 468);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(220, 36);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.GreenYellow;
            btnSaveChanges.Location = new Point(0, 426);
            btnSaveChanges.Margin = new Padding(4, 3, 4, 3);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(220, 36);
            btnSaveChanges.TabIndex = 4;
            btnSaveChanges.Text = "Сохранить изменения";
            btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.GreenYellow;
            btnEdit.Location = new Point(0, 383);
            btnEdit.Margin = new Padding(4, 3, 4, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(220, 36);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.GreenYellow;
            btnAdd.Location = new Point(0, 340);
            btnAdd.Margin = new Padding(4, 3, 4, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 36);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.YellowGreen;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(0, 48);
            cmbCategory.Margin = new Padding(4, 3, 4, 3);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(140, 23);
            cmbCategory.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.YellowGreen;
            txtTitle.Location = new Point(0, 18);
            txtTitle.Margin = new Padding(4, 3, 4, 3);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(282, 23);
            txtTitle.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.YellowGreen;
            groupBox1.Controls.Add(rbLow);
            groupBox1.Controls.Add(rbMedium);
            groupBox1.Controls.Add(rbHigh);
            groupBox1.Location = new Point(644, 76);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(233, 115);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Приоритет";
            // 
            // rbLow
            // 
            rbLow.AutoSize = true;
            rbLow.Location = new Point(8, 76);
            rbLow.Margin = new Padding(4, 3, 4, 3);
            rbLow.Name = "rbLow";
            rbLow.Size = new Size(66, 19);
            rbLow.TabIndex = 2;
            rbLow.Text = "Низкий";
            rbLow.UseVisualStyleBackColor = true;
            // 
            // rbMedium
            // 
            rbMedium.AutoSize = true;
            rbMedium.Checked = true;
            rbMedium.Location = new Point(8, 50);
            rbMedium.Margin = new Padding(4, 3, 4, 3);
            rbMedium.Name = "rbMedium";
            rbMedium.Size = new Size(73, 19);
            rbMedium.TabIndex = 1;
            rbMedium.TabStop = true;
            rbMedium.Text = "Средний";
            rbMedium.UseVisualStyleBackColor = true;
            // 
            // rbHigh
            // 
            rbHigh.AutoSize = true;
            rbHigh.Location = new Point(8, 23);
            rbHigh.Margin = new Padding(4, 3, 4, 3);
            rbHigh.Name = "rbHigh";
            rbHigh.Size = new Size(74, 19);
            rbHigh.TabIndex = 0;
            rbHigh.Text = "Высокий";
            rbHigh.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.YellowGreen;
            groupBox2.Controls.Add(rbNotCompleted);
            groupBox2.Controls.Add(rbCompleted);
            groupBox2.Location = new Point(644, 198);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(233, 115);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Статус";
            // 
            // rbNotCompleted
            // 
            rbNotCompleted.AutoSize = true;
            rbNotCompleted.Checked = true;
            rbNotCompleted.Location = new Point(8, 48);
            rbNotCompleted.Margin = new Padding(4, 3, 4, 3);
            rbNotCompleted.Name = "rbNotCompleted";
            rbNotCompleted.Size = new Size(105, 19);
            rbNotCompleted.TabIndex = 1;
            rbNotCompleted.TabStop = true;
            rbNotCompleted.Text = "Не выполнена";
            rbNotCompleted.UseVisualStyleBackColor = true;
            // 
            // rbCompleted
            // 
            rbCompleted.AutoSize = true;
            rbCompleted.Location = new Point(8, 22);
            rbCompleted.Margin = new Padding(4, 3, 4, 3);
            rbCompleted.Name = "rbCompleted";
            rbCompleted.Size = new Size(88, 19);
            rbCompleted.TabIndex = 0;
            rbCompleted.Text = "Выполнена";
            rbCompleted.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Controls.Add(dgvTasks);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Список задач";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ((System.ComponentModel.ISupportInitialize)tasksBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbHigh;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.RadioButton rbLow;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbNotCompleted;
        private System.Windows.Forms.RadioButton rbCompleted;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label1;
        private BindingSource tasksBindingSource;
    }
}

