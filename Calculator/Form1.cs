namespace Calculator
{
    public partial class Form1 : Form
    {
        string Vs = "";
        bool isFirst = true;
        char opr;
        public Form1()
        {
            InitializeComponent();
        }

        public bool IsOperator(char opr)
        {
            return opr == '+' || opr == '-' || opr == '*' || opr == '/' || opr == '^' || opr == '%';
        }

        public int Precedence(char opr)
        {
            if (opr == '^')
                return 4;
            else if (opr == '*' || opr == '/' || opr == '%')
                return 3;
            else if (opr == '+' || opr == '-')
                return 2;
            else
                return 0;
        }

        public string InfixToPostFix(string exp)
        {
            Stack<char> opr = new Stack<char>();
            string postFix = "";

            for (int i = 0; i < exp.Length; i++)
            {
                char c = exp[i];

                if (char.IsDigit(c))
                {
                    string num = "";
                    while (i < exp.Length && char.IsDigit(exp[i]))
                    {
                        num += exp[i];
                        i++;
                    }
                    i--;
                    postFix += num + " ";
                }
                else if (c == '(')
                {
                    opr.Push(c);
                }
                else if (c == ')')
                {
                    while (opr.Count > 0 && opr.Peek() != '(')
                    {
                        postFix += opr.Pop() + " ";
                    }
                    if (opr.Count > 0) opr.Pop(); // remove '('
                }
                else if (IsOperator(c))
                {
                    while (opr.Count > 0 && opr.Peek() != '(' && Precedence(opr.Peek()) >= Precedence(c))
                    {
                        if (opr.Peek() == '^' && c == '^')
                            break;

                        postFix += opr.Pop() + " ";
                    }
                    opr.Push(c);
                }
            }

            while (opr.Count > 0)
            {
                postFix += opr.Pop() + " ";
            }

            return postFix;
        }

        public int Calculator(int f, int s, char opr)
        {
            switch (opr)
            {
                case '+': return f + s;
                case '-': return f - s;
                case '*': return f * s;
                case '/': return f / s;
                case '%': return f % s;
                case '^':
                    int v = 1;
                    for (int i = 0; i < s; i++)
                        v *= f;
                    return v;
                default: return 0;
            }
        }

        public int Evaluate(string exp)
        {
            Stack<int> values = new Stack<int>();
            string postFix = InfixToPostFix(exp);

            for (int i = 0; i < postFix.Length; i++)
            {
                char c = postFix[i];
                if (c == ' ') continue;

                if (IsOperator(c))
                {
                    int sec = values.Pop();
                    int first = values.Pop();
                    int result = Calculator(first, sec, c);
                    values.Push(result);
                }
                else
                {
                    string num = "";
                    while (i < postFix.Length && char.IsDigit(postFix[i]))
                    {
                        num += postFix[i];
                        i++;
                    }
                    values.Push(int.Parse(num));
                }
            }
            return values.Peek();
        }

        private void Divide_Click(object sender, EventArgs e)
        {
            opr = '/';
            Display.Text += opr;
            Vs += opr.ToString();
        }

        private void One_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "1";
            Vs += "1";
        }

        private void Two_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "2";
            Vs += "2";
        }

        private void Three_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "3";
            Vs += "3";
        }

        private void Four_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "4";
            Vs += "4";
        }

        private void Five_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "5";
            Vs += "5";
        }

        private void Six_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "6";
            Vs += "6";
        }

        private void Seven_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "7";
            Vs += "7";
        }

        private void Eight_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "8";
            Vs += "8";
        }

        private void Nine_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "9";
            Vs += "9";
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "0";
            Vs += "0";
        }

        private void OpenBracket_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += "(";
            Vs += "(";
        }

        private void CloseBracket_Click(object sender, EventArgs e)
        {
            if (isFirst)
            {
                Display.Text = "";
                isFirst = false;
            }
            Display.Text += ")";
            Vs += ")";
        }

        private void Multiply_Click(object sender, EventArgs e)
        {
            opr = '*';
            Display.Text += opr;
            Vs += opr.ToString();
        }

        private void Minus_Click(object sender, EventArgs e)
        {
            opr = '-';
            Display.Text += opr;
            Vs += opr.ToString();
        }

        private void Plus_Click(object sender, EventArgs e)
        {
            opr = '+';
            Display.Text += opr;
            Vs += opr.ToString();
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            long result = Evaluate(Vs);
            Display.Text = result.ToString();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            Display.Text = "0";
            isFirst = true;
            Vs = "";
        }

        private void Modulus_Click(object sender, EventArgs e)
        {
            opr = '%';
            Display.Text += opr;
            Vs += opr.ToString();
        }

        private void ClearEntry_Click(object sender, EventArgs e)
        {
            Vs = Vs.Remove(Vs.Length - 1);
            if (Vs.Length == 0)
            {
                Display.Text = "0";
                isFirst = true;
            }
            else
            {
                Display.Text = Vs;
            }
        }

        private void Power_Click(object sender, EventArgs e)
        {
            opr = '^';
            Display.Text += opr;
            Vs += opr.ToString();
        }
    }
}
