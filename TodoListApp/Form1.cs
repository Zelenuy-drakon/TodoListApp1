using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TodoListApp;
namespace TodoListApp
{
    public partial class Form1 : Form
    {
        private DataTable tasksTable;
        private string dataFilePath = "tasks.xml";
        private int currentEditRowIndex = -1;
        public Form1()
        {
            InitializeComponent();
            InitializeDataTable();
            SetupComboBox();
            LoadTasksFromFile();
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnSaveChanges.Click += btnSaveChanges_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvTasks.AutoGenerateColumns = true; // Автоматическое создание колонок
            dgvTasks.DataSource = tasksBindingSource;

        }
        private int currentEditId = -1;
        private void InitializeDataTable()
        {
            tasksTable = new DataTable("Tasks");
            tasksTable.Columns.Add("Название", typeof(string));
            tasksTable.Columns.Add("Категория", typeof(string));
            tasksTable.Columns.Add("Приоритет", typeof(string));
            tasksTable.Columns.Add("Статус", typeof(string));

            dgvTasks.DataSource = tasksTable;
        }

        private void SetupComboBox()
        {
            cmbCategory.Items.AddRange(new string[] { "Работа", "Учёба", "Дом", "Личное" });
            cmbCategory.SelectedIndex = 0;
        }
        private string GetSelectedPriority()
        {
            if (rbHigh.Checked) return "Высокий";
            if (rbMedium.Checked) return "Средний";
            return "Низкий";
        }

        private string GetSelectedStatus()
        {
            return rbCompleted.Checked ? "Выполнена" : "Не выполнена";
        }


        /*private void LoadTaskToFields(DataGridViewRow row)
        {
            if (row == null) return;
            txtTitle.Text = row.Cells["Название"].Value?.ToString() ?? "";
            cmbCategory.SelectedItem = row.Cells["Категория"].Value?.ToString();
            string priority = row.Cells["Приоритет"].Value?.ToString();
            rbHigh.Checked = (priority == "Высокий");
            rbMedium.Checked = (priority == "Средний");
            rbLow.Checked = (priority == "Низкий");
            string status = row.Cells["Статус"].Value?.ToString();
            rbCompleted.Checked = (status == "Выполнена");
            rbNotCompleted.Checked = (status == "Не выполнена");
        }*/
        private void ClearInputFields()
        {
            
            txtTitle.Clear();
            cmbCategory.SelectedIndex = 0;
            rbMedium.Checked = true;
            rbNotCompleted.Checked = true;
            currentEditId = -1;
            dgvTasks.ClearSelection();

        }
        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void SaveTasksToFile()
        {
            try
            {
                tasksTable.WriteXml(dataFilePath, XmlWriteMode.WriteSchema);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadTasksFromFile()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    tasksTable.ReadXmlSchema(dataFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
            using (var context = new ApplicationDbContext())
            {
                context.Database.Migrate();
            }
            LoadTasks();

        }
        private void LoadTasks()
        {
            using (var context = new ApplicationDbContext())
            {
                var tasks = context.Tasks.ToList();
                tasksBindingSource.DataSource = tasks;
            }
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTasksToFile();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            var newTask = new Task
            {
                Title = txtTitle.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString(),
                Priority = GetSelectedPriority(),
                Status = GetSelectedStatus()
            };

            using (var context = new ApplicationDbContext())
            {
                context.Tasks.Add(newTask);
                context.SaveChanges();
            }

            ClearInputFields();
            LoadTasks();

        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selectedTask = tasksBindingSource.Current as Task;
            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для редактирования.");
                return;
            }

            txtTitle.Text = selectedTask.Title;
            cmbCategory.SelectedItem = selectedTask.Category;

            switch (selectedTask.Priority)
            {
                case "Высокий": rbHigh.Checked = true; break;
                case "Средний": rbMedium.Checked = true; break;
                case "Низкий": rbLow.Checked = true; break;
            }
            rbCompleted.Checked = (selectedTask.Status == "Выполнена");
            rbNotCompleted.Checked = (selectedTask.Status == "Не выполнена");
            currentEditId = selectedTask.Id;

        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (currentEditId == -1)
            {
                MessageBox.Show("Сначала нажмите «Редактировать» для выбора задачи.");
                return;
            }

            if (!IsInputValid()) return;

            using (var context = new ApplicationDbContext())
            {
                var taskToUpdate = context.Tasks.Find(currentEditId);
                if (taskToUpdate != null)
                {
                    taskToUpdate.Title = txtTitle.Text.Trim();
                    taskToUpdate.Category = cmbCategory.SelectedItem.ToString();
                    taskToUpdate.Priority = GetSelectedPriority();
                    taskToUpdate.Status = GetSelectedStatus();

                    context.SaveChanges();
                }
            }

            ClearInputFields();
            LoadTasks();
            currentEditId = -1;

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selectedTask = tasksBindingSource.Current as Task;
            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления.");
                return;
            }

            DialogResult result = MessageBox.Show("Удалить задачу?", "Подтверждение",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (var context = new ApplicationDbContext())
                {
                    context.Tasks.Remove(selectedTask);
                    context.SaveChanges();
                }
                LoadTasks();
                ClearInputFields();
            }

        }
    }
}
