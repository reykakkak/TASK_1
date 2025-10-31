namespace TaskManagerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.ComboBox comboBoxPriority;
        private System.Windows.Forms.DateTimePicker dateTimePickerDueDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Timer timerNotifications;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.comboBoxPriority = new System.Windows.Forms.ComboBox();
            this.dateTimePickerDueDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.timerNotifications = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();

            // listBoxTasks
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.ItemHeight = 16;
            this.listBoxTasks.Location = new System.Drawing.Point(20, 20);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(400, 180);

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(450, 20);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(200, 22);
            this.txtTitle.PlaceholderText = "Введите название задачи";

            // txtDescription
            this.txtDescription.Location = new System.Drawing.Point(450, 60);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(200, 60);
            this.txtDescription.PlaceholderText = "Введите описание задачи";

            // comboBoxPriority
            this.comboBoxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPriority.Location = new System.Drawing.Point(450, 140);
            this.comboBoxPriority.Name = "comboBoxPriority";
            this.comboBoxPriority.Size = new System.Drawing.Size(200, 24);

            // dateTimePickerDueDate
            this.dateTimePickerDueDate.Location = new System.Drawing.Point(450, 180);
            this.dateTimePickerDueDate.Name = "dateTimePickerDueDate";
            this.dateTimePickerDueDate.Size = new System.Drawing.Size(200, 22);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(450, 220);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(200, 30);
            this.btnAdd.Text = "Добавить задачу";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnRemove
            this.btnRemove.Location = new System.Drawing.Point(20, 220);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(190, 30);
            this.btnRemove.Text = "Удалить задачу";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            // btnComplete
            this.btnComplete.Location = new System.Drawing.Point(230, 220);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(190, 30);
            this.btnComplete.Text = "Отметить как выполнено";
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            // timerNotifications
            this.timerNotifications.Tick += new System.EventHandler(this.timerNotifications_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(680, 280);
            this.Controls.Add(this.listBoxTasks);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.comboBoxPriority);
            this.Controls.Add(this.dateTimePickerDueDate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnComplete);
            this.Name = "Form1";
            this.Text = "Менеджер задач";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}