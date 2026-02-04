using Calculator.Parser.AST;
using Calculator.Parser;
using Calculator.Tokens;
using Calculator.Tokens.Types;
using Gtk;
using Calculator.Exceptions;

namespace Calculator;

public class Program
{
    public static double Evaluate(Parser.AST.Expression ex)
    {
        if (ex is BinaryExpression b) return EvaluateOp(Evaluate(b.Left), b.Op, Evaluate(b.Right), ex.Position);
        if (ex is NumberExpression n) return n.Number;
        throw new CalcException("Unkown expression", ex.Position);
    }

    public static double EvaluateOp(double x1, string op, double x2, int pos)
    {
        switch (op)
        {
            case "+" : return x1 + x2;
            case "-" : return x1 - x2;
            case "/" : return x1 / x2;
            case "*" : return x1 * x2;
            default : throw new CalcException("Unknown operator " + op, pos);
        }
    }

    public static double Calculate(string source)
    {
        var tokens = new Lexer(source).Tokenize();
        var expressions = new Parser.Parser(tokens).Parse();
        return Evaluate(expressions[0]);
    }


    public static void OnButtonClicked(Button sender, EventArgs args)
    {
        if (sender.Label == null) return;
        Proccess(sender.Label);
    }

    public static void Proccess(string text)
    {
        if (MainLabel == null || ResultLabel == null) return;
        if (MainLabel.Label_ == null) MainLabel.Label_ = "";
        if (text == "⌫") 
        {
            try 
            {
                if (MainLabel.Label_.Length > 0)
                {
                    if (MainLabel.Label_.EndsWith("<span foreground='red'>") || MainLabel.Label_.EndsWith("</span>"))
                        MainLabel.Label_ = MainLabel.Label_.Replace("<span foreground='red'>", "").Replace("</span>", "");
                    MainLabel.Label_ = MainLabel.Label_[0..(MainLabel.Label_.Length - 1)];
                }
            }
            catch
            {
                MainLabel.Label_ = "";
                ResultLabel.Label_ = "Calculator error!";
            }
        }
        else if (text != "=")
        {
            MainLabel.Label_ += text;
        }
        else
        {
            try 
            {
                MainLabel.Label_ = Calculate(MainLabel.Label_).ToString();
                ResultLabel.Label_ = "";
            }
            catch (CalcException ex)
            {
                try 
                {
                    MainLabel.Label_ = MainLabel.Label_.Replace("<span foreground='red'>", "").Replace("</span>", "");
                    MainLabel.SetMarkup(MainLabel.Label_[0..(ex.Position)] + 
                    $"<span foreground='red'>{MainLabel.Label_[ex.Position]}</span>" + MainLabel.Label_[(ex.Position + 1)..(MainLabel.Label_.Length)]);
                    }
                catch
                {
                    
                }
                ResultLabel.Label_ = "error";
            }
            catch
            {
                
            }
            return;
        }

        if (MainLabel.Label_.Length != 0) 
        {
            try 
            {
                ResultLabel.Label_ = Calculate(MainLabel.Label_).ToString();
            }
            catch
            {

            }
        }
        else ResultLabel.Label_ = "";
    }

    public static Label? MainLabel;
    public static Label? ResultLabel;

    public static Application InitApp()
    {
        var app = Application.New("com.slnx", Gio.ApplicationFlags.FlagsNone);

        var buttonList = new[]
        {
            "=","+","-","*","/","backspace","(",")",","
        };

        app.OnActivate += (sender,_) =>
        {
            var builder = new Builder("builder.ui");

            Window? window = (Window?) builder.GetObject("window");

            if (window is null) throw new Exception("builder.ui does not contains a window object");
            
            var keyController = EventControllerKey.New();
            
            var keysDictionary = new Dictionary<uint, string>()
            {
                {Gdk.Constants.KEY_0, "0"},
                {Gdk.Constants.KEY_1, "1"},
                {Gdk.Constants.KEY_2, "2"},
                {Gdk.Constants.KEY_3, "3"},
                {Gdk.Constants.KEY_4, "4"},
                {Gdk.Constants.KEY_5, "5"},
                {Gdk.Constants.KEY_6, "6"},
                {Gdk.Constants.KEY_7, "7"},
                {Gdk.Constants.KEY_8, "8"},
                {Gdk.Constants.KEY_9, "9"},
                {Gdk.Constants.KEY_BackSpace, "⌫"},
                {Gdk.Constants.KEY_plus, "+"},
                {Gdk.Constants.KEY_minus, "-"},
                {Gdk.Constants.KEY_slash, "/"},
                {Gdk.Constants.KEY_asterisk, "*"},
                {Gdk.Constants.KEY_equal, "="},
                {Gdk.Constants.KEY_parenleft, "("},
                {Gdk.Constants.KEY_parenright, ")"},
                {Gdk.Constants.KEY_comma, ","},
            };

            keyController.OnKeyPressed += (sender, key) =>
            {
                if (keysDictionary.ContainsKey(key.Keyval))
                {
                    Proccess(keysDictionary[key.Keyval]);
                    return true;
                }
                else return false;
            };

            window.AddController(keyController);

            var css = CssProvider.New();
            css.LoadFromPath("style.css");
            Gtk.StyleContext.AddProviderForDisplay(
                Gdk.Display.GetDefault(),
                css,
                800
            );

            for (int i = 0; i < 10; i++)
            {
                var @object = builder.GetObject(i.ToString());
                if (@object is Button button) button.OnClicked += OnButtonClicked;
            }

            for (int i = 0; i < buttonList.Length; i++)
            {
                var @object = builder.GetObject(buttonList[i]);
                if (@object is Button button) button.OnClicked += OnButtonClicked;
            }

            if (builder.GetObject("mainlabel") is Label label) 
            {
                MainLabel = label;
                MainLabel.UseMarkup = true;
            }
            if (builder.GetObject("resultlabel") is Label res) ResultLabel = res;

            window.Application = (Application) sender;

            window.Show();
        };

        return app;
    }

    public static void Main()
    {
        Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
        Console.WriteLine(Directory.GetCurrentDirectory());
        InitApp().RunWithSynchronizationContext(null);
    }
}
