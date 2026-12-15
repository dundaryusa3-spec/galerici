using System.Linq;
using System.Threading.Tasks;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_d;

public partial class ShopScene
{
    private static readonly Vector3 ReaderPoint = new(2.82f, 1.048f, 2.66f);
    private static readonly Vector3 TapPoint = ReaderPoint + new Vector3(0, .047f, .088f);
    private Label3D readerDisplay;
    private StandardMaterial3D readerLight;
    private bool chargingCard;
    private bool readerOff;

    private void UpdateReaderPower()
    {
        if (chargingCard || readerDisplay == null || readerOff == Game.OutageNow) return;
        readerOff = Game.OutageNow;
        if (readerOff) DisplayReader("", "10161f");
        else DisplayReader("READY", "a0cecb");
    }

    private static StandardMaterial3D ReaderPart(Node3D parent, Vector3 size, Vector3 pos, string hex)
    {
        var material = new StandardMaterial3D { AlbedoColor = new Color(hex), Roughness = .57f };
        parent.AddChild(new MeshInstance3D {
            Position = pos, Mesh = new BoxMesh { Size = size }, MaterialOverride = material
        });
        return material;
    }

    private static Label3D ReaderText(Node3D parent, Vector3 pos, string text, float scale, string hex)
    {
        var label = new Label3D {
            Text = text, Position = pos, Rotation = new Vector3(-Mathf.Pi / 2, Mathf.Pi, 0),
            Font = Type1419_p.FontBold, FontSize = 52, PixelSize = scale, OutlineSize = 0,
            Modulate = new Color(hex)
        };
        parent.AddChild(label);
        return label;
    }

    private void DisplayReader(string text, string hex)
    {
        readerDisplay.Text = text;
        readerLight.AlbedoColor = readerLight.Emission = new Color(hex);
    }

    private void BuildCardReader()
    {
        var reader = new Node3D { Name = "CardReader", Position = ReaderPoint };
        AddChild(reader);
        ReaderPart(reader, new(.169f,.058f,.286f), new(0,-.018f,0), "141a23");
        ReaderPart(reader, new(.184f,.036f,.302f), new(0,.008f,0), "374455");
        ReaderPart(reader, new(.167f,.009f,.284f), new(0,.027f,0), "202938");
        // The NFC pad sits beyond the display so the card never covers the receipt.
        ReaderPart(reader, new(.15f,.008f,.084f), new(0,.035f,.088f), "435566");
        for (int i = 0; i < 3; i++)
        {
            var arc = new TorusMesh { InnerRadius = .012f + .007f*i, OuterRadius = .015f + .007f*i,
                Rings = 24, RingSegments = 5 };
            reader.AddChild(new MeshInstance3D { Mesh = arc, Position = new(0,.04f,.088f),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color("b7d9ea") } });
        }
        readerLight = ReaderPart(reader, new(.15f,.006f,.056f), new(0,.035f,.008f), "a0cecb");
        readerLight.EmissionEnabled = true;
        readerLight.EmissionEnergyMultiplier = .55f;
        readerDisplay = ReaderText(reader, new(0,.0395f,.008f), "READY", .00048f, "0d2334");
        DisplayReader("READY", "a0cecb");
        for (int row = 0; row < 4; row++)
        for (int col = 0; col < 3; col++)
        {
            Vector3 pos = new((1-col)*.047f,.036f,-.042f-row*.026f);
            var key = row == 3 ? new[]{"×","0","✓"}[col] : (row*3+col+1).ToString();
            ReaderPart(reader, new(.04f,.01f,.021f), pos,
                key == "×" ? "ca4440" : key == "✓" ? "2ba66b" : "657686");
            ReaderText(reader, pos + Vector3.Up*.0058f, key, .00031f, "fbf8ec");
        }
    }

    private Node3D CreateBankCard()
    {
        var card = new Node3D { Name = "CustomerBankCard", Visible = false };
        AddChild(card);
        ReaderPart(card, new(.112f,.003f,.071f), Vector3.Zero, "1250a2");
        ReaderPart(card, new(.112f,.0007f,.012f), new(0,.0016f,-.021f), "17bfcc");
        ReaderPart(card, new(.023f,.001f,.017f), new(.032f,.0019f,.006f), "ffd57c").Metallic = .45f;
        for (int i = -1; i <= 1; i++)
            ReaderPart(card, new(.023f,.0003f,.0009f), new(.032f,.0025f,.006f+i*.004f), "ac833b");
        ReaderText(card, new(-.023f,.002f,-.001f), "DEBIT", .00029f, "ffffff");
        return card;
    }

    public async Task<bool> PlayCardPayment(Type863_A ticket)
    {
        if (chargingCard || Game.OutageNow || ticket == null || !ticket.PaymentRequired || ticket.AdvancePaid != 0 ||
            ticket.EnsurePaymentMethod() != "Card" || Actors == null || readerDisplay == null) return false;
        Actor customer = Actors.Customers.FirstOrDefault(c => c.Visit?.Ticket == ticket);
        // A saved, unpaid order can outlive its in-memory visitor.
        bool restored = customer == null;
        if (restored)
        {
            var profile = ticket.Customer;
            if (string.IsNullOrEmpty(profile?.Model)) return false;
            customer = Actors.Method166_A(profile.Model, profile.Id * 7919 + 13,
                Layout.Method18698_A("queue_0").field17895_A, 180f, profile.Name);
        }
        var rig = customer?.Rig;
        if (rig == null)
        {
            if (restored) Actors.Method167_A(customer);
            return false;
        }

        chargingCard = true;
        var card = CreateBankCard();
        var start = customer.GlobalTransform;
        var view = Camera.Transform;
        float fov = Camera.Fov;
        var gait = (rig.field374_a, rig.field375_B, rig.field376_a);
        var look = rig.LookTarget;
        Vector3 contact = ToGlobal(TapPoint);
        Vector3 stand = ToGlobal(new Vector3(TapPoint.X-.19f, 0, TapPoint.Z+.408f));
        stand.Y = start.Origin.Y;
        var approach = new Transform3D(new Basis(Vector3.Up, Mathf.Pi), stand);
        var close = new Transform3D(Basis.Identity, ReaderPoint + new Vector3(.30f,.55f,-.53f))
            .LookingAt(TapPoint + new Vector3(-.055f,.12f,.04f), Vector3.Up);
        Vector3 last = start.Origin;
        float lastTime = 0;
        bool approved = false, interrupted = false;
        DisplayReader("TAP CARD", "fac665");
        static float Ease(float time, float begin, float end) => Mathf.SmoothStep(0,1,(time-begin)/(end-begin));
        try
        {
            var tween = CreateTween();
            tween.TweenMethod(Callable.From<float>(time =>
            {
                if (interrupted || !IsInstanceValid(customer) || !IsInstanceValid(rig) || !customer.IsInsideTree())
                {
                    interrupted = true;
                    return;
                }
                float dt = Mathf.Max(.0001f,time-lastTime);
                lastTime = time;
                float step = Ease(time,0,1.14f) * (1-Ease(time,3.28f,4.46f));
                float focus = Ease(time,.1f,1.52f) * (1-Ease(time,3.16f,4.46f));
                float reach = Ease(time,.48f,1.35f) * (1-Ease(time,3.13f,3.96f));
                float tap = Ease(time,1.36f,2.02f) * (1-Ease(time,2.68f,3.22f));
                Camera.Transform = view.InterpolateWith(close,focus);
                Camera.Fov = Mathf.Lerp(fov,48f,focus);
                customer.GlobalTransform = start.InterpolateWith(approach,step);
                float distance = last.DistanceTo(customer.GlobalPosition);
                last = customer.GlobalPosition;
                rig.field375_B = distance / dt;
                rig.field376_a = rig.field375_B > .08f;
                rig.field374_a = Mathf.PosMod(rig.field374_a +
                    distance/Mathf.Max(.2f, 2*rig.Method294_A(Mathf.Max(.2f,rig.field375_B))), 1f);

                // Lift above the reader, settle the card, then trace the return arc.
                var palm = contact + new Vector3(.014f,.012f,.021f);
                var lifted = new Vector3(.04f,.223f,.18f);
                rig.CardTarget = rig.ToLocal(palm + lifted * (1-tap));
                rig.CardReach = reach;
                rig.Method298_A(rig.ToLocal(contact));
                rig.Method302_A(dt,true);
                card.Visible = reach > .04f;
                var held = rig.CardGrip + new Vector3(-.014f,-.012f,-.021f);
                card.GlobalPosition = held.Lerp(contact,tap);
                card.Rotation = new Vector3(-.40f*(1-tap),.24f*(1-tap),-.18f*(1-tap));
                if (!approved && time >= 2.29f && tap > .99f)
                {
                    approved = true;
                    DisplayReader("APPROVED", "57e793");
                    Type841_x.Audio?.Method561_A("ui_confirm");
                }
            }), 0f,4.46f,4.46f);
            await ToSignal(tween, Tween.SignalName.Finished);
            return approved && !interrupted;
        }
        finally
        {
            if (IsInstanceValid(card)) card.QueueFree();
            if (IsInstanceValid(Camera)) { Camera.Transform = view; Camera.Fov = fov; }
            if (IsInstanceValid(readerDisplay)) DisplayReader("READY", "a0cecb");
            if (IsInstanceValid(customer) && IsInstanceValid(rig))
            {
                rig.CardReach = 0;
                rig.Method298_A(look);
                (rig.field374_a,rig.field375_B,rig.field376_a) = gait;
                customer.GlobalTransform = start;
                rig.Method302_A(0,true);
                if (restored) Actors.Method167_A(customer);
            }
            chargingCard = false;
        }
    }
}
