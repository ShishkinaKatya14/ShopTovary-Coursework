using Курсовая_РПМ._Товары_ИСПП_24_2_9;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;


namespace Курсовая_РПМ._Товары_ИСПП_24_2._9
{
    public partial class Form1 : Form
    {
        bool isFormLoaded = false;
        public Form1()
        {
            InitializeComponent();
        }
        private string _currentRole;

        public Form1(string login = "admin", string role = "Администратор")
        {
            InitializeComponent();
            _currentRole = role;
            this.Text = $"Магазин товары — [{login} ({role})]";

            if (_currentRole != "Администратор")
            {
                button1.Enabled = false;                
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            ZagruzitVseTovary();
            ZapolnitKategorii();
            ZapolnitDiapazonyCen();
            ZapolnitMenyuFayl();
            isFormLoaded = true;
        }

        private void ZagruzitVseTovary()
        {
            try
            {
                var db = new DatabaseHelper();
                var tovary = db.LoadAllTovary();
                dataGridView1.DataSource = tovary;
                PereimenovatKolonki();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ZapolnitKategorii()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все категории");
            comboBox1.Items.Add("Молочные продукты");
            comboBox1.Items.Add("Мясо и птица");
            comboBox1.Items.Add("Овощи и фрукты");
            comboBox1.Items.Add("Хлеб и выпечка");
            comboBox1.Items.Add("Бакалея");
            comboBox1.Items.Add("Напитки");
            comboBox1.Items.Add("Сладости");
            comboBox1.Items.Add("Консервы");
            comboBox1.SelectedIndex = 0;
        }

        private void ZapolnitDiapazonyCen()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Любая цена");
            comboBox2.Items.Add("до 100");
            comboBox2.Items.Add("100 – 500");
            comboBox2.Items.Add("500 – 1000");
            comboBox2.Items.Add("1000 – 5000");
            comboBox2.Items.Add("от 5000");
            comboBox2.SelectedIndex = 0;
        }

        private void ZapolnitMenyuFayl()
        {
            comboActions.Items.Clear();
            comboActions.Items.Add("Сохранить");
            comboActions.Items.Add("Экспорт");
            comboActions.Items.Add("Печать");
            comboActions.SelectedIndex = -1;
        }

        private void comboActions_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

           
            bool isClosedButton = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            string text = (isClosedButton || e.Index < 0) ? "Файл" : comboActions.Items[e.Index].ToString();

            TextRenderer.DrawText(
                e.Graphics,
                text,
                e.Font,
                e.Bounds,
                e.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left
            );

            if (!isClosedButton)
                e.DrawFocusRectangle();
        }




        private void PereimenovatKolonki()
        {
            if (dataGridView1.Columns["Kod"] != null)
                dataGridView1.Columns["Kod"].HeaderText = "Код";
            if (dataGridView1.Columns["Naimenovanie"] != null)
                dataGridView1.Columns["Naimenovanie"].HeaderText = "Наименование";
            if (dataGridView1.Columns["Kategoriya"] != null)
                dataGridView1.Columns["Kategoriya"].HeaderText = "Категория";
            if (dataGridView1.Columns["Cena"] != null)
                dataGridView1.Columns["Cena"].HeaderText = "Цена";
            if (dataGridView1.Columns["Kolichestvo"] != null)
                dataGridView1.Columns["Kolichestvo"].HeaderText = "Количество";
            if (dataGridView1.Columns["Aliasy"] != null)
                dataGridView1.Columns["Aliasy"].Visible = false;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string zapros = textBox1.Text.Trim();
                    if (string.IsNullOrEmpty(zapros))
                        ZagruzitVseTovary();
                    else
                    {
                        var db = new DatabaseHelper();
                        var rezultat = db.SearchTovary(zapros);
                        dataGridView1.DataSource = rezultat;
                        PereimenovatKolonki();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var db = new DatabaseHelper();
                var tovary = db.FilterByCategory(comboBox1.Text);
                dataGridView1.DataSource = tovary;
                PereimenovatKolonki();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var db = new DatabaseHelper();
                var tovary = db.FilterByPrice(comboBox2.Text);
                dataGridView1.DataSource = tovary;
                PereimenovatKolonki();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var db = new DatabaseHelper();
                List<Tovar> tovary;

                if (checkBox1.Checked)
                    tovary = db.LoadOnlyInStock();
                else
                    tovary = db.LoadAllTovary();

                dataGridView1.DataSource = tovary;
                PereimenovatKolonki();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            if (form.ShowDialog() == DialogResult.OK)
            {
                ZagruzitVseTovary();
            }
        }
        private void button2_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e) { }

        private void contextMenuStrip2_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void редактироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выделите товар для редактирования!");
                return;
            }

            if (dataGridView1.CurrentRow.DataBoundItem is Tovar selectedTovar)
            {
                var form = new Form3(selectedTovar);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ZagruzitVseTovary(); 
                }
            }
        }

        private void обновитьToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ZagruzitVseTovary();
        }

        private void экспортToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ExportDirectlyToExcel();
        }


       
        private void удалитьToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (_currentRole != "Администратор")
            {
                MessageBox.Show("У вас нет прав для удаления товаров!", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выделите товар для удаления!");
                return;
            }

            string kod = dataGridView1.CurrentRow.Cells["Kod"].Value.ToString();
            string naim = dataGridView1.CurrentRow.Cells["Naimenovanie"].Value.ToString();

            var result = MessageBox.Show($"Удалить товар \"{naim}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var db = new DatabaseHelper();
                    db.DeleteTovar(kod);
                    ZagruzitVseTovary();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[e.RowIndex].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[0];
            }

        }
        private void SaveDataToFile(string filePath)
        {
            using (var writer = new System.IO.StreamWriter(filePath, false, new System.Text.UTF8Encoding(true)))

            {

                writer.WriteLine("Код;Наименование;Категория;Цена;Количество");

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Kod"].Value != null)
                    {
                        string kod = row.Cells["Kod"].Value.ToString();
                        string naim = row.Cells["Naimenovanie"].Value.ToString();
                        string kat = row.Cells["Kategoriya"].Value.ToString();
                        string cena = row.Cells["Cena"].Value.ToString();
                        string kol = row.Cells["Kolichestvo"].Value.ToString();

                        writer.WriteLine($"{kod};{naim};{kat};{cena};{kol}");
                    }
                }
            }
        }

        private void comboActions_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string vibor = comboActions.SelectedItem?.ToString();

           
            comboActions.SelectedIndex = -1;

            if (vibor == "Сохранить")
            {
                SaveToFileWithDialog();
            }
            else if (vibor == "Экспорт")
            {
                ExportDirectlyToExcel();
            }
            else if (vibor == "Печать")
            {
                PrintTable();
            }
        }

        
        private void SaveToFileWithDialog()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста, нечего сохранять!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.BeginInvoke(new Action(() =>
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Таблица Excel (*.csv)|*.csv";
                    saveFileDialog.Title = "Сохранить таблицу товаров";
                    saveFileDialog.FileName = $"Товары_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
                    {
                        try
                        {
                            SaveDataToFile(saveFileDialog.FileName);
                            MessageBox.Show("Файл успешно сохранен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }));
        }

        
        private void ExportDirectlyToExcel()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста, нечего экспортировать!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tempPath = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    $"Экспорт_товаров_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                );

                SaveDataToFile(tempPath);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть таблицу: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
     
        private int printRowIndex = 0;

        private void PrintTable()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста, нечего печатать!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = "Список товаров";

            // Сбрасываем счётчик строк КАЖДЫЙ раз перед началом предпросмотра и перед самой печатью!
            printDoc.BeginPrint += (s, ev) => { printRowIndex = 0; };
            printDoc.PrintPage += PrintDoc_PrintPage;

            using (PrintPreviewDialog previewDialog = new PrintPreviewDialog())
            {
                previewDialog.Document = printDoc;
                previewDialog.WindowState = FormWindowState.Maximized;
                previewDialog.ShowDialog(this);
            }
        }


        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 14, FontStyle.Bold);
            Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            Font rowFont = new Font("Arial", 10, FontStyle.Regular);

            int leftMargin = e.MarginBounds.Left;
            int topMargin = e.MarginBounds.Top;
            int y = topMargin;

            int[] colWidths = { 125, 210, 150, 80, 75 };
            string[] headers = { "Код", "Наименование", "Категория", "Цена", "Кол-во" };
            string[] colNames = { "Kod", "Naimenovanie", "Kategoriya", "Cena", "Kolichestvo" };

            e.Graphics.DrawString($"Список товаров ({DateTime.Now:dd.MM.yyyy})", titleFont, Brushes.Black, leftMargin, y);
            y += 35;

            int x = leftMargin;
            for (int i = 0; i < headers.Length; i++)
            {
                Rectangle rect = new Rectangle(x, y, colWidths[i], 28);
                e.Graphics.FillRectangle(Brushes.LightGray, rect);
                e.Graphics.DrawRectangle(Pens.Black, rect);
                e.Graphics.DrawString(headers[i], headerFont, Brushes.Black, x + 4, y + 6);
                x += colWidths[i];
            }
            y += 28;

            while (printRowIndex < dataGridView1.Rows.Count)
            {
                if (y + 25 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataGridViewRow row = dataGridView1.Rows[printRowIndex];
                x = leftMargin;

                for (int i = 0; i < colNames.Length; i++)
                {
                    string val = row.Cells[colNames[i]].Value?.ToString() ?? "";
                    Rectangle rect = new Rectangle(x, y, colWidths[i], 25);
                    e.Graphics.DrawRectangle(Pens.Black, rect);
                    e.Graphics.DrawString(val, rowFont, Brushes.Black, new RectangleF(x + 4, y + 4, colWidths[i] - 6, 20));
                    x += colWidths[i];
                }

                y += 25;
                printRowIndex++;
            }

            e.HasMorePages = false;
        }
    }
}


    


