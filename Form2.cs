using Курсовая_РПМ._Товары_ИСПП_24_2_9;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Курсовая_РПМ._Товары_ИСПП_24_2._9
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Молочные продукты");
            comboBox1.Items.Add("Мясо и птица");
            comboBox1.Items.Add("Овощи и фрукты");
            comboBox1.Items.Add("Хлеб и выпечка");
            comboBox1.Items.Add("Бакалея");
            comboBox1.Items.Add("Напитки");
            comboBox1.Items.Add("Сладости");
            comboBox1.Items.Add("Консервы");
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;

            PrimenitDizayn();
        }

        private void PrimenitDizayn()
        {
            this.BackColor = Color.White;

            Color btnBlue = Color.FromArgb(180, 212, 245);       
            Color btnBorder = Color.FromArgb(100, 150, 205);
            Color fieldBg = Color.FromArgb(238, 246, 255);       


            // Кнопка "Сохранить"
            button2.FlatStyle = FlatStyle.Flat;
            button2.BackColor = btnBlue;
            button2.ForeColor = Color.FromArgb(25, 45, 70);
            button2.FlatAppearance.BorderColor = btnBorder;
            button2.FlatAppearance.BorderSize = 1;
            button2.Cursor = Cursors.Hand;

            // Кнопка "Отмена"
            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = Color.FromArgb(242, 246, 250);
            button1.ForeColor = Color.FromArgb(40, 50, 65);
            button1.FlatAppearance.BorderColor = Color.LightSteelBlue;
            button1.FlatAppearance.BorderSize = 1;
            button1.Cursor = Cursors.Hand;

            // Светло-голубой фон для полей ввода и списка
            comboBox1.BackColor = fieldBg;
            textBox1.BackColor = fieldBg;
            textBox2.BackColor = fieldBg;
            textBox3.BackColor = fieldBg;
            textBox4.BackColor = fieldBg;
            textBox5.BackColor = fieldBg;
        }

        // Кнопка "Сохранить"
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Заполните все обязательные поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(textBox3.Text, out decimal cena))
                {
                    MessageBox.Show("Цена должна быть числом!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox4.Text, out int kolichestvo))
                {
                    MessageBox.Show("Количество должно быть целым числом!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tovar = new Tovar
                {
                    Kod = textBox5.Text.Trim(),
                    Naimenovanie = textBox1.Text.Trim(),
                    Kategoriya = comboBox1.Text,
                    Cena = cena,
                    Kolichestvo = kolichestvo,
                    Aliasy = textBox2.Text.Trim()
                };

                var db = new DatabaseHelper();
                db.AddTovar(tovar);

                MessageBox.Show("Товар успешно добавлен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Отмена"
        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
