namespace Курсовая_РПМ._Товары_ИСПП_24_2._9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            checkBox1 = new CheckBox();
            dataGridView1 = new DataGridView();
            contextMenuStrip2 = new ContextMenuStrip(components);
            редактироватьToolStripMenuItem1 = new ToolStripMenuItem();
            обновитьToolStripMenuItem1 = new ToolStripMenuItem();
            удалитьToolStripMenuItem1 = new ToolStripMenuItem();
            экспортToolStripMenuItem1 = new ToolStripMenuItem();
            button1 = new Button();
            редактироватьToolStripMenuItem = new ToolStripMenuItem();
            обновитьToolStripMenuItem = new ToolStripMenuItem();
            удалитьToolStripMenuItem = new ToolStripMenuItem();
            экспортToolStripMenuItem = new ToolStripMenuItem();
            comboActions = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(25, 26);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(489, 27);
            textBox1.TabIndex = 6;
            textBox1.KeyDown += textBox1_KeyDown;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.White;
            comboBox1.Location = new Point(25, 79);
            comboBox1.Margin = new Padding(4, 5, 4, 5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(180, 28);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.Location = new Point(334, 79);
            comboBox2.Margin = new Padding(4, 5, 4, 5);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(180, 28);
            comboBox2.TabIndex = 4;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // checkBox1
            // 
            checkBox1.Location = new Point(554, 14);
            checkBox1.Margin = new Padding(4, 5, 4, 5);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(156, 88);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Не показывать \r\nесли нет \r\nв наличии";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.ContextMenuStrip = contextMenuStrip2;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(25, 130);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(685, 254);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(20, 20);
            contextMenuStrip2.Items.AddRange(new ToolStripItem[] { редактироватьToolStripMenuItem1, обновитьToolStripMenuItem1, удалитьToolStripMenuItem1, экспортToolStripMenuItem1 });
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(187, 100);
            contextMenuStrip2.Opening += contextMenuStrip2_Opening;
            // 
            // редактироватьToolStripMenuItem1
            // 
            редактироватьToolStripMenuItem1.Name = "редактироватьToolStripMenuItem1";
            редактироватьToolStripMenuItem1.Size = new Size(186, 24);
            редактироватьToolStripMenuItem1.Text = "Редактировать";
            редактироватьToolStripMenuItem1.Click += редактироватьToolStripMenuItem_Click;
            // 
            // обновитьToolStripMenuItem1
            // 
            обновитьToolStripMenuItem1.Name = "обновитьToolStripMenuItem1";
            обновитьToolStripMenuItem1.Size = new Size(186, 24);
            обновитьToolStripMenuItem1.Text = "Обновить";
            обновитьToolStripMenuItem1.Click += обновитьToolStripMenuItem2_Click;
            // 
            // удалитьToolStripMenuItem1
            // 
            удалитьToolStripMenuItem1.Name = "удалитьToolStripMenuItem1";
            удалитьToolStripMenuItem1.Size = new Size(186, 24);
            удалитьToolStripMenuItem1.Text = "Удалить";
            удалитьToolStripMenuItem1.Click += удалитьToolStripMenuItem2_Click;
            // 
            // экспортToolStripMenuItem1
            // 
            экспортToolStripMenuItem1.Name = "экспортToolStripMenuItem1";
            экспортToolStripMenuItem1.Size = new Size(186, 24);
            экспортToolStripMenuItem1.Text = "Экспорт";
            экспортToolStripMenuItem1.Click += экспортToolStripMenuItem2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(25, 409);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(156, 35);
            button1.TabIndex = 1;
            button1.Text = "Добавить товар";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // редактироватьToolStripMenuItem
            // 
            редактироватьToolStripMenuItem.Name = "редактироватьToolStripMenuItem";
            редактироватьToolStripMenuItem.Size = new Size(32, 19);
            // 
            // обновитьToolStripMenuItem
            // 
            обновитьToolStripMenuItem.Name = "обновитьToolStripMenuItem";
            обновитьToolStripMenuItem.Size = new Size(32, 19);
            // 
            // удалитьToolStripMenuItem
            // 
            удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            удалитьToolStripMenuItem.Size = new Size(32, 19);
            // 
            // экспортToolStripMenuItem
            // 
            экспортToolStripMenuItem.Name = "экспортToolStripMenuItem";
            экспортToolStripMenuItem.Size = new Size(32, 19);
            // 
            // comboActions
            // 
            comboActions.AutoCompleteCustomSource.AddRange(new string[] { "Файл", "Экспорт", "Печать" });
            comboActions.DrawMode = DrawMode.OwnerDrawFixed;
            comboActions.DropDownStyle = ComboBoxStyle.DropDownList;
            comboActions.FormattingEnabled = true;
            comboActions.Items.AddRange(new object[] { "Файл", "Печать", "Экспорт" });
            comboActions.Location = new Point(554, 416);
            comboActions.Name = "comboActions";
            comboActions.Size = new Size(156, 28);
            comboActions.TabIndex = 8;
            comboActions.DrawItem += comboActions_DrawItem;
            comboActions.SelectionChangeCommitted += comboActions_SelectionChangeCommitted;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 469);
            Controls.Add(comboActions);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(checkBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Магазин товары";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private ToolStripMenuItem редактироватьToolStripMenuItem;
        private ToolStripMenuItem обновитьToolStripMenuItem;
        private ToolStripMenuItem удалитьToolStripMenuItem;
        private ToolStripMenuItem экспортToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip2;
        private ToolStripMenuItem редактироватьToolStripMenuItem1;
        private ToolStripMenuItem обновитьToolStripMenuItem1;
        private ToolStripMenuItem удалитьToolStripMenuItem1;
        private ToolStripMenuItem экспортToolStripMenuItem1;
        private ComboBox comboActions;
    }
}