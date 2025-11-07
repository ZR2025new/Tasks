namespace Task
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input1 = textBox1.Text;
            if (string.IsNullOrEmpty(input1) || input1.All(char.IsDigit))
            {
                // Если строка пустая или состоит только из цифр - нет результата
                textBox2.Text = "";
                return; // Выход из метода
            }
            string result = "";
            int count = 1;
            for (int i = 1; i <= input1.Length; i++)
            {
                // Если текущий символ равен предыдущему и строка не закончилась
                if (i < input1.Length && input1[i] == input1[i - 1])
                {
                    count++;
                }
                else
                {
                    if (count > 1) result += input1[i - 1] + count.ToString();
                    else result += input1[i - 1];
                    count = 1;
                }
            }

            textBox2.Text = result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input2 = textBox1.Text;
            if (string.IsNullOrEmpty(input2) || input2.All(char.IsDigit))
            {
                // Если строка пустая или состоит только из цифр - нет результата
                textBox2.Text = "";
                return; // Выход из метода
            }
            ;
            string result = "";
            int i = 0;
            while (i < input2.Length)
            {
                char symbol = input2[i];
                i++;
                // Сборка всех цифр после символа
                string numbers = "";
                while (i < input2.Length && char.IsDigit(input2[i]))
                {
                    numbers += input2[i];
                    i++;
                }
                // Если есть цифры, повтор символа
                if (numbers != "" && int.TryParse(numbers, out int count))
                {
                    result += new string(symbol, count);
                }
                else
                {
                    // Если цифр нет, добавение символа
                    result += symbol;
                }
            }
            textBox2.Text = result;
        }
    }
}