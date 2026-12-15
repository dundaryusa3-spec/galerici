using System;
using System.Globalization;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_m;
namespace Recovered_r;
public class SosyPaymentDialog : Type2110_U
{
    private readonly Type863_A ticket;
    private VBoxContainer body;
    private Label status,amount;
    private long change;
    private string digits="";
    private bool busy;
    public SosyPaymentDialog(Type863_A job)
    {
        ticket=job;field13976_A=680;field13975_B=false;
    }
    private static string Money(long n)=>"Rp "+n.ToString("N0",CultureInfo.GetCultureInfo("id-ID"));
    private Label Text(string value,int size=23)
    {
        var label=Type1419_p.Method14071_A(value,size,Type1419_p.field13940_c,true,HorizontalAlignment.Left);
        body.AddChild(label);return label;
    }
    private void Button(Container parent,string text,Action action)
    {
        var b=new Button {Text=text,CustomMinimumSize=new Vector2(140,48),SizeFlagsHorizontal=SizeFlags.ExpandFill};
        b.Pressed+=action;parent.AddChild(b);
    }
    protected override void Virtual_A(VBoxContainer box)
    {
        body=box;Text("PAYMENT · #"+ticket.No,32);Text("Agreed price: "+Money(ticket.Price),28);
        Text("Collect payment, then carry the device to your workbench.",20);
        paymentBody=new VBoxContainer();body.AddChild(paymentBody);
        if (ticket.EnsurePaymentMethod() == "Cash")
        {
            Row("Customer has cash only.");
            ShowCash();
        }
        else
        {
            Row("Customer has a card only.");
            ShowCard();
        }
        Button(body,"Close",()=>{if(!busy)Method14116_C();});
    }
    private VBoxContainer paymentBody;
    private bool CanCollect(string method) =>
        !IsClosing && ticket.PaymentRequired && ticket.AdvancePaid == 0 && ticket.EnsurePaymentMethod() == method;
    private Label Row(string text,int size=24)
    {
        var l=Type1419_p.Method14071_A(text,size,Type1419_p.field13940_c,true,HorizontalAlignment.Left);paymentBody.AddChild(l);return l;
    }
    private void ShowCash()
    {
        long tender=((ticket.Price+49999)/50000)*50000;
        if(tender==ticket.Price)tender+=50000;
        Row("Customer hands you: "+Money(tender),26);
        amount=Row("Change prepared: Rp 0");
        var notes=new GridContainer {Columns=3};paymentBody.AddChild(notes);
        foreach(long value in new long[]{100000,50000,20000,10000,5000,2000,1000,500,100})
        {long denomination=value;Button(notes,Money(value),()=>{change+=denomination;amount.Text="Change prepared: "+Money(change);});}
        status=Row("Count the notes and hand back the correct change.",20);
        var actions=new HBoxContainer();paymentBody.AddChild(actions);
        Button(actions,"Clear change",()=>{change=0;amount.Text="Change prepared: Rp 0";});
        Button(actions,"Hand over change",()=>{
            if(change!=tender-ticket.Price){status.Text="Incorrect change. Count it again.";Type841_x.Audio?.Method561_A("ui_error",-8f);return;}
            Complete("Cash");
        });
    }
    private void ShowCard()
    {
        Row("Enter the amount before the customer taps their card.",26);
        amount=Row("Terminal amount: Rp 0",28);
        var keys=new GridContainer {Columns=3};paymentBody.AddChild(keys);
        foreach(string digit in new[]{"1","2","3","4","5","6","7","8","9","Clear","0","00"})
        {string key=digit;Button(keys,key,()=>{if(busy)return;if(key=="Clear")digits=digits.Length>0?digits[..^1]:"";else if(digits.Length<9)digits+=key;amount.Text="Terminal amount: "+Money(long.TryParse(digits,out long n)?n:0);});}
        status=Row("Enter the agreed amount, then request the card payment.",20);
        Button(paymentBody,"Charge card",async()=>{
            if(busy || !CanCollect("Card"))return;
            if(Type841_x.Sim.OutageNow){status.Text="No power.";return;}
            if(!long.TryParse(digits,out long entered)||entered!=ticket.Price){status.Text="The amount does not match the agreed price.";return;}
            busy=true;field13974_a=false;status.Text="Reading card… Waiting for approval…";
            field13983_A.Hide();field13982_A.Hide();
            bool approved = Type841_x.Shop != null && await Type841_x.Shop.PlayCardPayment(ticket);
            if(!GodotObject.IsInstanceValid(this) || !IsInsideTree() || IsClosing)return;
            busy=false;field13974_a=true;
            if (approved && CanCollect("Card") && entered == ticket.Price)
            {
                Complete("Card");
                return;
            }
            field13982_A.Show();field13983_A.Show();
            status.Text="Card payment failed. Try again or close the register.";
        });
    }
    private void Complete(string method)
    {
        if(!CanCollect(method))return;
        ticket.AdvancePaid=ticket.Price;
        Type841_x.Sim.Method12189_b(ticket.AdvancePaid,"Advance payment #"+ticket.No+" · "+method);
        Type841_x.State.Today.Income+=ticket.AdvancePaid;Type841_x.State.TotalIncome+=ticket.AdvancePaid;
        Type841_x.Audio?.Method561_A("cash_register");
        Type841_x.Sim.SosyFinishPayment(ticket);
        Type1041_u.Method9930_B(Type841_x.State);
        if(Type841_x.Shop!=null)Type841_x.Shop.CarriedTicket=ticket;
        Method14116_C();
    }
}
