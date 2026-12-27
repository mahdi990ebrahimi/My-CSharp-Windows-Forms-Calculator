using System.Globalization;
using System.Drawing.Drawing2D;

namespace My_Calculator
{
    public partial class Form1 : Form
    {
        string entry = "0";
        bool startNew = true;
        decimal total;       // نتیجه تا اینجا
        string op = "";      // عملگر انتخاب‌شده
        bool hasOperand;     // آیا عدد دوم وارد شده؟

        public Form1()
        {
            InitializeComponent();

            foreach (Button button in tableLayoutPanel1.Controls.OfType<Button>())
            {
                button.Resize += (s, e) => RoundCorners(button, 20);
                RoundCorners(button, 20);
            }
        }
        void RoundCorners(Button button, int radius)
        {
            int d = radius * 2;   // قطر دایره‌ی گوشه
            if (button.Width < d || button.Height < d) return;

            using var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);                                  // بالا چپ
            path.AddArc(button.Width - d, 0, d, d, 270, 90);                   // بالا راست
            path.AddArc(button.Width - d, button.Height - d, d, d, 0, 90);     // پایین راست
            path.AddArc(0, button.Height - d, d, d, 90, 90);                   // پایین چپ
            path.CloseFigure();

            button.Region = new Region(path);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            string key = ((Button)sender!).Text;

            // اگر قبلاً خطا رخ داده، از اول شروع کن
            if (lblDisplay.Text == "Error") Reset();

            try
            {
                if (key == "." || (key.Length == 1 && char.IsDigit(key[0])))
                {
                    InputDigit(key);
                }
                else if (key == "÷" || key == "×" || key == "−" || key == "+")
                {
                    SetOperator(key);
                }
                else if (key == "=")
                {
                    Calculate();
                }
                else if (key == "C")
                {
                    Reset();
                }
                else if (key == "CE")
                {
                    entry = "0";
                    startNew = true;
                    hasOperand = true;
                }
                else if (key == "⌫" && !startNew)
                {
                    entry = entry.Substring(0, entry.Length - 1);
                    if (entry == "" || entry == "-") entry = "0";
                }
                else if (key == "±" && entry != "0")
                {
                    entry = entry.StartsWith("-") ? entry.Substring(1) : "-" + entry;
                    hasOperand = true;
                }

                lblDisplay.Text = entry;
            }
            catch (Exception ex) when (ex is DivideByZeroException || ex is OverflowException)
            {
                Reset();
                lblDisplay.Text = "Error";
            }
        }

        void InputDigit(string key)
        {
            if (startNew)
            {
                if (op == "") lblHistory.Text = "";
                entry = "0";
                startNew = false;
            }
            hasOperand = true;

            if (key == ".")
            {
                if (!entry.Contains('.')) entry += ".";
            }
            else if (entry == "0") entry = key;
            else if (entry.Length < 16) entry += key;
        }

        void SetOperator(string next)
        {
            if (op == "") total = ToNumber(entry);
            else if (hasOperand) total = Apply(total, ToNumber(entry));

            op = next;
            entry = ToText(total);
            lblHistory.Text = entry + " " + op;
            startNew = true;
            hasOperand = false;
        }

        void Calculate()
        {
            if (op == "") return;

            decimal result = Apply(total, ToNumber(entry));

            lblHistory.Text = ToText(total) + " " + op + " " + entry + " =";
            entry = ToText(result);
            op = "";
            startNew = true;
        }

        decimal Apply(decimal a, decimal b)
        {
            if (op == "+") return a + b;
            if (op == "−") return a - b;
            if (op == "×") return a * b;
            return a / b;
        }

        // همیشه «.» را علامت اعشار در نظر می‌گیرد، حتی اگر ویندوز فارسی باشد
        decimal ToNumber(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

        string ToText(decimal value) =>
            value.ToString("0.##########", CultureInfo.InvariantCulture);

        void Reset()
        {
            entry = "0";
            total = 0;
            op = "";
            startNew = true;
            hasOperand = false;
            lblHistory.Text = "";
        }
    }
}