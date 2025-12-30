using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Animation;
using System.Security.Cryptography;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
   
    class CalculationException : Exception
    {
        public CalculationException()
            : base() { }

        public CalculationException(string message)
            : base(message) { }

        public CalculationException(string message, Exception inner)
            : base(message, inner) { }
    }
    class Calculator
    {
        public List<string> EvalAddExpression(string expr)
        {
            List<string> tokens = new List<string>();

            for (int i = 0; i < expr.Length; i++)
            {

                if (char.IsWhiteSpace(expr[i]))
                    continue;

                if (char.IsDigit(expr[i]))
                {
                    int start = i;

                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.')) i++;

                    for (int j = start + 1; j < i; j++)
                    {
                        if (expr[j] == '.')
                        {
                            for (int k = j + 1; k < i; k++)
                            {
                                if (expr[k] == '.')
                                    throw new CalculationException("You wrote . after .");
                            }
                            if (j == i - 1)
                                throw new CalculationException("You wrote . after .");

                        }

                    }
                    tokens.Add(expr[start..i]);

                    i--;
                }

                else if (char.IsLetter(expr[i]))
                {

                    int start = i;

                    while (i < expr.Length && char.IsLetter(expr[i])) i++;

                    string token = expr[start..i].ToLower();

                    string[] allowedFuncs = { "sin", "cos", "tg", "ctg", "sqrt", "abs", "pi","e" };

                    if (allowedFuncs.Contains(token))
                    {
                        if (token == "pi")
                            tokens.Add(Math.PI.ToString());
                        else if (token == "e")
                            tokens.Add(Math.E.ToString());
                        else
                            tokens.Add(token);
                    }
                    else
                    {
                        throw new CalculationException();
                    }
                    i--;
                }

                
                else if ("+-*/()%^".Contains(expr[i]))
                {
                    tokens.Add(expr[i].ToString());
                }

                else
                {
                    throw new CalculationException();
                }
            }




            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];
               
                if (i > 0 && double.TryParse(token, out double curr) && double.TryParse(tokens[i - 1], out double prev))
                {
                    throw new CalculationException("Number after number without operator!");
                }
                if (i > 0 && "+-*/^%".Contains(token) && "+-*/^%".Contains(tokens[i - 1]))
                {
                    if (tokens[i - 1] == ")")
                        continue;

                    if (token == "-" && tokens[i - 1] == "(")
                        continue;

                    throw new CalculationException("Operator after operator without number!");
                }
                if (token == "(" && i > 0 && "+-*/(".Contains(tokens[i - 1]))
                {
                    continue;
                }

                if (token == ")" && i + 1 < tokens.Count && "+-*/".Contains(tokens[i + 1]))
                {
                    continue;
                }

                if (token == "sin" || token == "cos" || token == "tg" || token == "ctg" || token == "sqrt" || token == "abs")
                {
                    if (i + 1 >= tokens.Count || tokens[i + 1] != "(")
                        throw new CalculationException($"Function '{token}' must be followed by '('");

                    int openParens = 1;
                    int j = i + 2;
                    while (j < tokens.Count && openParens > 0)
                    {
                        if (tokens[j] == "(") openParens++;
                        else if (tokens[j] == ")") openParens--;
                        j++;
                    }

                    if (openParens != 0)
                        throw new CalculationException($"Function '{token}' has unmatched parentheses");
                }
                if (i >= tokens.Count || token == "(")
                {
                    int openParens = 1;
                    int j = i + 1;
                    while (j < tokens.Count && openParens > 0)
                    {
                        if (tokens[j] == "(") openParens++;
                        else if (tokens[j] == ")") openParens--;
                        j++;
                    }
                    if (openParens != 0)
                        throw new CalculationException($"Function '{token}' has unmatched parentheses");
                }
                if (token == "-" && (i == 0 || tokens[i - 1] == "("))
                {
                    if (i + 1 >= tokens.Count)
                        throw new CalculationException("Minus sign is not followed by a number!");

                    if (double.TryParse(tokens[i + 1], out _))
                    {
                        tokens[i + 1] = "-" + tokens[i + 1];
                        tokens.RemoveAt(i);
                        i--;
                    }
                }


            }
            if (tokens.Count > 0 && "+-*/^%".Contains(tokens[tokens.Count - 1]))
            {
                throw new CalculationException("Write Full Expression!");
            }
            return tokens;
        }


        public string ExprToString(string opr, string val1, string val2)
        {

            string result = null;
            switch (opr)
            {
                case "+":
                    result = (double.Parse(val1) + double.Parse(val2)).ToString();
                    break;
                case "-":
                    result = (double.Parse(val1) - double.Parse(val2)).ToString();
                    break;
                case "/":
                    result = double.Parse(val2) != 0 ? (double.Parse(val1) / double.Parse(val2)).ToString() : "NaN";
                    break;
                case "*":
                    result = (double.Parse(val1) * double.Parse(val2)).ToString();
                    break;
                case "%":
                    result = ((double.Parse(val1) * double.Parse(val2)) / 100).ToString();
                    break;
                case "^":
                    result = (Math.Pow(double.Parse(val1),double.Parse(val2))).ToString();
                    break;

            }
            return result;
        }


        public string EvalFunction(string func, string value)
        {
            double val = double.Parse(value);
            return func switch
            {
                "sin" => Math.Sin(val).ToString(),
                "cos" => Math.Cos(val).ToString(),
                "tg" => Math.Tan(val).ToString(),
                "ctg" => (1 / Math.Tan(val)).ToString(),
                "sqrt" => Math.Sqrt(val).ToString(),
                "abs" => Math.Abs(val).ToString(),
            };
        }


        Dictionary<string, int> precedence = new Dictionary<string, int>
        {
            { "^", 3 },
            { "*", 2 },
            { "/", 2 },
            { "%", 2 },
            { "+", 1 },
            { "-", 1 }
        };


        public string EvaluateTokens(List<string> tokens)
        {
            Stack<double> values = new Stack<double>();
            Stack<string> ops = new Stack<string>();

            for (int i = 0; i < tokens.Count; i++)
            {
                string token = tokens[i];

                if (double.TryParse(token, out double num))
                {
                    values.Push(num);
                }
                else if ("+-*/%^".Contains(token))
                {
                    while (ops.Count > 0 && precedence[ops.Peek()] >= precedence[token])
                    {
                        string op = ops.Pop();
                        double b = values.Pop();
                        double a = values.Pop();
                        values.Push(double.Parse(ExprToString(op, a.ToString(), b.ToString())));
                    }
                    
                    ops.Push(token);
                }
                else if (token == "sin" || token == "cos" || token == "tg" || token == "ctg" || token == "sqrt" || token == "abs")
                {
                    i++;
                    string arg = tokens[i];
                    values.Push(double.Parse(EvalFunction(token, arg)));
                }
            }

            while (ops.Count > 0)
            {
                string op = ops.Pop();
                double b = values.Pop();
                double a = values.Pop();
                values.Push(double.Parse(ExprToString(op, a.ToString(), b.ToString())));
            }


            return values.Pop().ToString();
        }

        public string Compute(string calculation)
        {
            List<string> tokens = EvalAddExpression(calculation);
            List<int> index = new List<int>();

            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i] == "(")
                {
                    index.Add(i);
                }
                else if (tokens[i] == ")")
                {
                    if (index.Count == 0)
                        throw new CalculationException("Unmatched ')'");

                    int start = index[index.Count - 1];
                    int end = i;

                    List<string> innerTokens = tokens.GetRange(start + 1, end - start - 1);

                    string result = EvaluateTokens(innerTokens);

                    tokens.RemoveRange(start, end - start + 1);
                    tokens.Insert(start, result);

                    index.RemoveAt(index.Count - 1);

                    i = start;
                }
            }

            string finalResult = EvaluateTokens(tokens);

            return finalResult;
        }

    }

    public partial class MainWindow : Window
    {
        private bool lastInputWasError = false;

        public MainWindow()
        {
            InitializeComponent();
            
            foreach(UIElement el in MainRoot.Children)
            {

                if(el is Button button)
                {
                    button.Click += Button_Click;
                }
                else
                {
                    continue;
                }
            }
        }

        private bool advancedShown = false;
        private double originalButtonWidth = 90;  
        private double originalButtonHeight = 70; 
        private double shrunkButtonWidth = 65;   
        private double shrunkButtonHeight = 50;  

        private void ToggleAdvanced()
        {
            advancedShown = !advancedShown; 

            double targetWidth = advancedShown ? shrunkButtonWidth : originalButtonWidth;
            double targetHeight = advancedShown ? shrunkButtonHeight : originalButtonHeight;

            if (advancedShown)
            {
                if (MainRoot.ColumnDefinitions.Count < 6)
                {
                    MainRoot.ColumnDefinitions.Insert(0, new ColumnDefinition { Width = new GridLength(targetWidth + 10) });
                }
                if(MainRoot.RowDefinitions.Count < 8)
                {
                    MainRoot.RowDefinitions.Insert(1,new RowDefinition { Height = new GridLength (targetHeight + 10) });
                }
                foreach (var child in MainRoot.Children)
                {
                    if (child is Button btn && btn.Visibility == Visibility.Visible &&
                        btn != BtnSin && btn != BtnCos && btn != BtnTan &&
                        btn != BtnCtg && btn != BtnSqrt && btn != BtnAbs && btn != BtnPow && btn != BtnOpenScope && btn != BtnCloseScope && btn != BtnE)
                    {
                        int col = Grid.GetColumn(btn);
                        int row = Grid.GetRow(btn);
                        
                        if (advancedShown)
                        {
                            if (btn == BtnSW)
                            {
                                Grid.SetRow(btn, row + 1);
                            }
                            else
                            {
                                Grid.SetRow(btn, row + 1);
                                Grid.SetColumn(btn, col + 1);
                            }

                        }
                        else
                        {
                            if (btn == BtnSW)
                            {
                                Grid.SetRow(btn, row - 1);
                            }
                            else
                            {
                                Grid.SetRow(btn, row - 1);
                                Grid.SetColumn(btn, col - 1);
                            }
                        }
                    }
                }

            }
            else
            {
                if (MainRoot.ColumnDefinitions.Count > 4 && MainRoot.RowDefinitions.Count > 6)
                {
                    MainRoot.ColumnDefinitions.RemoveAt(0);
                    MainRoot.RowDefinitions.RemoveAt(1);
                }

                foreach (var child in MainRoot.Children)
                {
                    if (child is Button btn && btn.Visibility == Visibility.Visible &&
                        btn != BtnSin && btn != BtnCos && btn != BtnTan &&
                        btn != BtnCtg && btn != BtnSqrt && btn != BtnAbs && btn != BtnPow && btn != BtnOpenScope && btn != BtnCloseScope && btn != BtnE)
                    {
                        int col = Grid.GetColumn(btn);
                        int row = Grid.GetRow(btn);
                        if (btn == BtnSW)
                        {
                            Grid.SetRow(btn, advancedShown ? row + 1 : row - 1);
                        }
                        else
                        {
                            Grid.SetColumn(btn, advancedShown ? col + 1 : col - 1);
                            Grid.SetRow(btn, advancedShown ? row + 1 : row - 1);
                        }
                    }
                }

            }

            foreach (var btn in new Button[] { BtnSin, BtnCos, BtnTan, BtnCtg, BtnSqrt, BtnAbs, BtnPow, BtnCloseScope, BtnOpenScope, BtnE,BtnSW })
            {
                if (btn == BtnSW)
                {
                    btn.Opacity = 0;
                    DoubleAnimation fadeAnim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));
                    btn.BeginAnimation(Button.OpacityProperty, fadeAnim);
                }
                else
                {
                    btn.Visibility = advancedShown ? Visibility.Visible : Visibility.Collapsed;
                    btn.Opacity = 0;
                    DoubleAnimation fadeAnim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));
                    btn.BeginAnimation(Button.OpacityProperty, fadeAnim);

                }
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button) e.OriginalSource;
            Calculator ob = new Calculator();
            string str = button.Content as string;
            if (str == "sin" || str == "cos" || str == "tg" || str == "ctg" || str == "abs" || str == "√")
                str += "("; 
            if (lastInputWasError && str != "=")
            {
                Output.Text = "0";
                lastInputWasError = false;
            }
            if (str == "C")
            {
                Output.Text = "0";
            }
            else if (str == "RM") {
                if(Output.Text.Length == 1)
                {
                    Output.Text = "0";
                    return;
                }
                Output.Text = Output.Text.Remove(Output.Text.Length-1); 
            }
            else if( str == "SW")
            {
                ToggleAdvanced();
            }
            else if(str == "=")
            {
                string value = null;
                try
                {
                    string expression = null;
                    foreach(char i in Output.Text)
                    {
                        switch (i)
                        {
                            case '√':
                                expression += "sqrt";
                                break;
                            case '×':
                                expression += "*";
                                break;
                            default:
                                expression += i;
                                break;

                        }
                    }
                    value = ob.Compute(expression);
                    lastInputWasError = false;
                }
                catch(CalculationException ex)
                {
                    Output.Text = ex.Message;
                    lastInputWasError = true;
                    return;
                }
                Output.Text = value;
            }
            else if(Output.Text == "0")
            {
                Output.Text = str;
            }
            else
            {
                Output.Text += str;

            }

        }

        
    }
}  