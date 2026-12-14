using System;
using System.Windows.Forms;
using Курсовая_РПМ._Товары_ИСПП_24_2_9;

namespace Курсовая_РПМ._Товары_ИСПП_24_2._9
{
    public partial class Form3 : Form
    {
        private Tovar _tovar;
        private string _oldKod; // Запоминаем старый код на случай, если его изменят

        // Конструктор принимает выбранный товар из Form1
        public Form3(Tovar tovar)
        {
            InitializeComponent();
            _tovar = tovar;
            _oldKod = tovar.Kod;
        }

        private void Form3_Load(object sender, EventArgs e)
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

            // Заполняем поля текущими данными товара
            textBox1.Text = _tovar.Naimenovanie;
            comboBox1.SelectedItem = _tovar.Kategoriya;
            if (comboBox1.SelectedIndex < 0 && comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            textBox3.Text = _tovar.Cena.ToString();
            textBox4.Text = _tovar.Kolichestvo.ToString();
            textBox5.Text = _tovar.Kod;
            textBox2.Text = _tovar.Aliasy;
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
                    MessageBox.Show("Заполните все обязательные поля!");
                    return;
                }

                if (!decimal.TryParse(textBox3.Text, out decimal cena))
                {
                    MessageBox.Show("Цена должна быть числом!");
                    return;
                }

                if (!int.TryParse(textBox4.Text, out int kolichestvo))
                {
                    MessageBox.Show("Количество должно быть целым числом!");
                    return;
                }

                var updatedTovar = new Tovar
                {
                    Kod = textBox5.Text.Trim(),
                    Naimenovanie = textBox1.Text.Trim(),
                    Kategoriya = comboBox1.Text,
                    Cena = cena,
                    Kolichestvo = kolichestvo,
                    Aliasy = textBox2.Text.Trim()
                };

                var db = new DatabaseHelper();
                db.UpdateTovar(updatedTovar, _oldKod);

                MessageBox.Show("Изменения сохранены!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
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
