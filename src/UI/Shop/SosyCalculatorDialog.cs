using System;
using System.Globalization;
using System.Linq;
using Godot;
using Recovered_a;
using Recovered_c;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class SosyCalculatorDialog : Type2110_U
{
    private decimal number, stored;
    private string operation = "";
    private bool replace = true;
    private Label display, expression;
    private static readonly CultureInfo Locale = CultureInfo.GetCultureInfo("id-ID");
    private static string Format(decimal value) => value.ToString("#,0.########", Locale);

    public SosyCalculatorDialog() { field13976_A = 490; }

    protected override void Virtual_A(VBoxContainer body)
    {
        var top = new HBoxContainer();
        body.AddChild(top);
        var title = Type1419_p.Method14071_A("CALCULATOR",31,Type1419_p.field13940_c,true,HorizontalAlignment.Left);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(title);
        top.AddChild(Type1419_p.Method14075_A("Close", BtnStyle.Cream,22,()=>Method14116_C()));

        var lcd = new PanelContainer();
        lcd.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(new Color("c2d3b5"),8,3,new Color("414b44"),6,10));
        body.AddChild(lcd);
        var lines = new VBoxContainer();
        lcd.AddChild(lines);
        expression = Type1419_p.Method14071_A(" ",20,new Color("435048"),true,HorizontalAlignment.Right);
        display = Type1419_p.Method14071_A("0",38,new Color("18322e"),true,HorizontalAlignment.Right);
        lines.AddChild(expression);
        lines.AddChild(display);
        var keys = new GridContainer { Columns = 4 };
        body.AddChild(keys);
        foreach (string key in new[]{"C","Back","%","÷","7","8","9","×","4","5","6","−","1","2","3","+","0","00","000","="})
        {
            var style = key switch {
                "C" => BtnStyle.Red, "=" => BtnStyle.Green,
                "+" or "−" or "×" or "÷" => BtnStyle.Yellow,
                _ => BtnStyle.Dark
            };
            var button = Type1419_p.Method14075_A(key,style,26,()=>Press(key));
            button.CustomMinimumSize = new Vector2(88,56);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            keys.AddChild(button);
        }
        var ticket = Type841_x.State?.Tickets.FirstOrDefault(t => t.PaymentRequired && t.AdvancePaid == 0 && t.State == TicketState.Queued);
        if (ticket != null)
            body.AddChild(Type1419_p.Method14075_A($"Change  ·  #{ticket.No}  −  Rp {Format(ticket.Price)}", BtnStyle.Cream,21,()=>{
                operation = "";
                expression.Text = $"{Format(number)} − {Format(ticket.Price)}";
                number -= ticket.Price;
                replace = true;
                Render();
            }));
    }

    private void Render()
    {
        display.Text = Format(number);
        display.AddThemeFontSizeOverride("font_size",display.Text.Length > 17 ? 23 : 38);
    }

    private void Press(string key)
    {
        if (char.IsDigit(key[0]))
        {
            if (replace) { number = 0; if (operation == "") expression.Text = " "; }
            replace = false;
            if (Format(number).Replace(".","").Length + key.Length <= 12)
                number = number * (key.Length == 1 ? 10 : key.Length == 2 ? 100 : 1000) + decimal.Parse(key, CultureInfo.InvariantCulture);
        }
        else if (key == "C")
        {
            number = stored = 0;
            operation = "";
            expression.Text = " ";
            replace = true;
        }
        else if (key == "Back")
        {
            if (!replace) number = decimal.Truncate(number / 10);
        }
        else if (key == "%")
        {
            number /= 100;
            replace = false;
        }
        else
        {
            if (!replace && operation != "")
            {
                expression.Text = $"{Format(stored)} {operation} {Format(number)}";
                try
                {
                    number = operation switch {
                        "+" => stored + number, "−" => stored - number,
                        "×" => stored * number, _ => stored / number
                    };
                    if (Math.Abs(number) >= 1000000000000m) throw new OverflowException();
                }
                catch (ArithmeticException)
                {
                    operation = "";
                    number = stored = 0;
                    replace = true;
                    display.Text = "Error";
                    return;
                }
            }
            stored = number;
            operation = key == "=" ? "" : key;
            if (operation != "") expression.Text = $"{Format(stored)} {operation}";
            replace = true;
        }
        Render();
    }
}
