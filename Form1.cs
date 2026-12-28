using System.Globalization;

namespace calculator_test
{
    public partial class Form1 : Form
    {
        string entry = "0";    // عدد روی صفحه
        string op = "";        // عملگر
        decimal total;         // عدد اول
        bool startNew = true;  // شروع عدد جدید؟

        public Form1()
        {
            InitializeComponent();
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // اعشار با نقطه
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            string key = ((Button)sender!).Text;
            if (entry == "Error") Reset();

            try
            {
                switch (key)
                {
                    case "+": case "−": case "×": case "÷":
                        if (op != "" && !startNew) Calculate();
                        total = decimal.Parse(entry);
                        op = key;
                        lblHistory.Text = entry + " " + op;
                        startNew = true;
                        break;

                    case "=": Calculate(); break;
                    case "C": Reset(); break;
                    case "CE": entry = "0"; startNew = false; break;

                    case "⌫":
                        if (!startNew) entry = entry[..^1];
                        if (entry == "" || entry == "-") entry = "0";
                        break;

                    case "±":
                        if (entry != "0")
                            entry = entry.StartsWith('-') ? entry[1..] : "-" + entry;
                        break;

                    default: InputDigit(key); break;
                }
            }
            catch   // تقسیم بر صفر یا عدد خیلی بزرگ
            {
                Reset();
                entry = "Error";
            }

            lblDisplay.Text = entry;
        }

        void InputDigit(string key)
        {
            if (startNew)
            {
                if (op == "") lblHistory.Text = "";
                entry = "0";
                startNew = false;
            }

            if (key == ".")
            {
                if (!entry.Contains('.')) entry += ".";
            }
            else if (entry == "0") entry = key;
            else if (entry.Length < 16) entry += key;
        }

        void Calculate()
        {
            if (op == "") return;

            decimal second = decimal.Parse(entry);
            decimal result = op switch
            {
                "+" => total + second,
                "−" => total - second,
                "×" => total * second,
                _ => total / second
            };

            lblHistory.Text = $"{total} {op} {entry} =";
            entry = result.ToString("0.##########");
            op = "";
            startNew = true;
        }

        void Reset()
        {
            entry = "0";
            op = "";
            total = 0;
            startNew = true;
            lblHistory.Text = "";
        }
    }
}
