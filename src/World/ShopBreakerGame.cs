using Godot;
using Recovered_G;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_d;

public partial class ShopScene
{
    // The same opening ring and closing torque gauge as Bench/Games/ScrewsGame.
    // Here the target is a world-space contact instead of a ticket's bench device.
    private Type568_j fuseDial;
    private Type573_K fuseTorque;
    private Node3D fuseDriver;
    private readonly Node3D[] fuseScrews = new Node3D[2];
    private readonly StandardMaterial3D[] fuseRings = new StandardMaterial3D[2];
    private readonly int[] fuseSlips = new int[2];
    private int? fusePointer;
    private Vector2 fusePosition;
    private int fuseIndex, fuseDone;
    private bool fuseClosing;
    private float fuseSwap, fuseHold, fuseTarget, fuseTurn, fuseSound, fuseSpeed, fuseWobble, fuseSlow;

    private void BuildFuseGame()
    {
        fuseDial = new Type568_j { Name = "BreakerDial" };
        fuseTorque = new Type573_K { Name = "BreakerTorque" };
        walkControls.AddChild(fuseDial);
        walkControls.AddChild(fuseTorque);

        fuseDriver = new Node3D { Name = "TerminalDriver", Visible = false };
        fuseHolder.AddChild(fuseDriver);
        var tool = Type1080_A.Method10167_A("res://assets/models/bench_tools/tool_screwdriver.glb");
        if (tool != null)
        {
            // The GLB origin is the tip. Align its Grip axis to the turning axis.
            tool.Rotation = new(Mathf.DegToRad(35), 0, 0);
            tool.Scale = Vector3.One * 1.6f;
            fuseDriver.AddChild(tool);
        }
    }

    private void ResetFuseGame(bool fault)
    {
        CancelFuseTurn();
        fuseClosing = false;
        fuseSwap = 0;
        fuseDone = 0;
        fuseSlips[0] = fuseSlips[1] = 0;
        fuseCore.Position = Vector3.Zero;
        SetFuseCore(fault);
        SetTerminals(fault);
    }

    private void SetFuseCore(bool burnt)
    {
        fuseCeramic.AlbedoColor = new Color(burnt ? "503636" : "f7eaca");
        burntLink.Visible = burnt;
        intactLink.Visible = !burnt;
    }

    private void SetTerminals(bool fault)
    {
        int count = fuseDone == 0 ? 0 : fuseDone == 3 ? 2 : 1;
        fuseCaption.Text = !fault ? "FUSE" : fuseClosing ? $"TORQUE {count}/2" : $"FUSE {count}/2";
        fuseCaption.PixelSize = fault ? .00115f : .0015f;
        for (int i = 0; i < 2; i++)
        {
            bool done = (fuseDone & (1 << i)) != 0;
            bool loose = fault && (fuseClosing != done);
            var color = !fault ? new Color("636b70") : done ? Type1419_p.field13945_F : Type1419_p.field13943_E;
            fuseRings[i].AlbedoColor = fuseRings[i].Emission = color;
            fuseRings[i].EmissionEnergyMultiplier = !fault ? 0 : done ? .45f : .8f;
            fuseScrews[i].Position = new(0, i == 0 ? .218f : -.218f, loose ? .049f : .026f);
            fuseScrews[i].Rotation = new(0, 0, loose ? 1.2f : 0);
        }
    }

    private void BeginFuseTurn(float height, int pointer, Vector2 screen)
    {
        if (fuseSwap > 0 || fuseDone == 3) return;
        int index = height >= 0 ? 0 : 1;
        // A contact can be selected directly, or through the central cartridge on a small screen.
        if ((fuseDone & (1 << index)) != 0)
        {
            if (Mathf.Abs(height) > .13f) return;
            index = 1 - index;
        }
        fuseIndex = index;
        fusePointer = pointer;
        fusePosition = screen;
        fuseHold = fuseSound = 0;
        fuseTurn = fuseClosing ? 0 : .46f + .06f * Mathf.Sin(streetTime * 2f);
        fuseTarget = fuseClosing ? (index == 0 ? .56f : .74f) : (index == 0 ? .13f : .68f);

        // Hard screw settings, including the player's tool and mobile timing allowances.
        float precision = Mathf.Clamp(Game.Method12182_aE("obeng") * .69f, .58f, 1.02f);
        fuseSlow = MiniGame.Method5669_A(Game.Method12187_af("obeng"));
        fuseSpeed = (fuseClosing ? .56f : .52f) * 1.36f / Mathf.Sqrt(precision);
        fuseWobble = Mathf.Clamp(Game.Method12371_aL("obeng"), .4f, .9f);
        fuseDial.field5047_C = ScrewsGame.Method4094_A(precision);
        if (fuseClosing)
        {
            fuseTorque.Value = 0;
            fuseTorque.Method4249_A(Type573_K.Mode.Live);
        }
        else
        {
            fuseDial.Needle = Mathf.PosMod(fuseTarget + fuseTurn, 1);
            fuseDial.Method4223_A(Type568_j.Mode.Live);
        }
        fuseDriver.Visible = true;
        UpdateFuseTurn(0);
    }

    private bool CaptureFusePointer(InputEvent e)
    {
        switch (e)
        {
            case InputEventScreenDrag drag when fusePointer == drag.Index:
                fusePosition = drag.Position;
                return true;
            case InputEventMouseMotion motion when fusePointer == -1:
                fusePosition = motion.Position;
                return true;
            case InputEventScreenTouch touch when fusePointer == touch.Index && !touch.Pressed:
                if (touch.Canceled) CancelFuseTurn();
                else ReleaseFuseTurn(touch.Position);
                return true;
            case InputEventMouseButton button when fusePointer == -1 && button.ButtonIndex == MouseButton.Left && !button.Pressed:
                ReleaseFuseTurn(button.Position);
                return true;
            default:
                return false;
        }
    }

    private void CancelFuseTurn()
    {
        if (!fusePointer.HasValue) return;
        fusePointer = null;
        fuseDriver.Visible = false;
        fuseDial.Method4223_A(Type568_j.Mode.Hidden);
        fuseTorque.Method4249_A(Type573_K.Mode.Hidden);
        SetTerminals(true);
    }

    private void ReleaseFuseTurn(Vector2 position)
    {
        if (!BreakerCoverOpen || !Game.BreakerNeedsRepair || BreakerTarget(position, out _) != 1 || fuseHold < .25f)
        {
            CancelFuseTurn();
            return;
        }
        float offset = fuseClosing
            ? fuseTorque.Value - (fuseTorque.field5093_c + fuseTorque.field5094_D) * .5f
            : Mathf.PosMod(fuseDial.Needle - fuseDial.field5046_b + .5f, 1) - .5f;
        float distance = Mathf.Abs(offset);
        bool hit = distance <= fuseDial.field5047_C + .007f;
        bool perfect = distance <= fuseDial.field5047_C / 3 + .0035f;
        fusePointer = null;
        fuseDriver.Visible = false;
        if (!hit)
        {
            int slips = Mathf.Min(3, ++fuseSlips[fuseIndex]);
            if (fuseClosing) fuseTorque.Method4251_A(slips, offset < 0, true);
            else fuseDial.Method4225_A(slips, true);
            Type841_x.Audio?.Method561_A(offset < 0 && fuseClosing ? "pry_click" : "screw_strip", -5f);
            SetTerminals(true);
            return;
        }
        if (fuseClosing) fuseTorque.Method4250_A(perfect);
        else fuseDial.Method4224_A(perfect);
        Type841_x.Audio?.Method561_A("screw_done", -4f, perfect ? 1.08f : 1f);
        fuseDone |= 1 << fuseIndex;
        SetTerminals(true);
        if (fuseDone != 3) return;
        if (!fuseClosing) fuseSwap = .58f;
        else if (Game.RepairBreaker()) Type841_x.Audio?.Method561_A("part_snap", -5f);
    }

    private void UpdateFuseGame(float dt)
    {
        if (fuseSwap > 0)
        {
            fuseSwap = Mathf.Max(0, fuseSwap - dt);
            float t = 1 - fuseSwap / .58f;
            if (t >= .5f && burntLink.Visible) SetFuseCore(false);
            float offset = Mathf.Sin(t * Mathf.Pi);
            fuseCore.Position = new(offset * offset * .13f, 0, .08f * offset);
            if (fuseSwap == 0)
            {
                fuseClosing = true;
                fuseDone = 0;
                fuseSlips[0] = fuseSlips[1] = 0;
                SetTerminals(true);
                Type841_x.Audio?.Method561_A("part_snap", -6f);
            }
        }
        if (!fusePointer.HasValue) return;
        if (!WalkAllowed || !BreakerCoverOpen || BreakerTarget(fusePosition, out _) != 1 || fuseHold > 4)
        {
            CancelFuseTurn();
            return;
        }
        UpdateFuseTurn(dt);
        if (fuseClosing && fuseTorque.Value >= 1) ReleaseFuseTurn(fusePosition);
    }

    private void UpdateFuseTurn(float dt)
    {
        fuseHold += dt;
        float drift = fuseWobble * (fuseClosing ? .03f : .035f) * Mathf.Sin(fuseHold * 3.4f);
        float surge = 1 + fuseWobble * (.42f * Mathf.Sin(fuseHold * 5.6f + fuseIndex) +
                                      .22f * Mathf.Sin(fuseHold * 14.5f + fuseIndex));
        float center = fuseTarget + drift;
        float half = fuseDial.field5047_C;
        float distance = fuseClosing ? fuseTorque.Value - center : Mathf.PosMod(fuseDial.Needle - center + .5f, 1) - .5f;
        float speed = fuseSpeed * surge * (Mathf.Abs(distance) <= half ? fuseSlow : 1);
        if (fuseClosing)
        {
            fuseTorque.Method4248_A(center - half, center + half, 1f / 3, fuseSlips[fuseIndex]);
            fuseTorque.Value += speed * dt;
        }
        else
        {
            fuseDial.Method4222_A(center, fuseSlips[fuseIndex]);
            fuseDial.Needle = Mathf.PosMod(fuseDial.Needle - speed * dt, 1);
        }
        fuseTurn += dt * 9 * surge * (fuseClosing ? -1 : 1);
        var screw = fuseScrews[fuseIndex];
        screw.Rotation = new(0, 0, fuseTurn);
        float lift = fuseClosing ? 1 - Mathf.Clamp(fuseTorque.Value / center, 0, 1) : Mathf.Min(1, fuseHold);
        screw.Position = new(0, screw.Position.Y, .026f + lift * .023f);
        fuseDriver.Position = screw.Position + Vector3.Back * .013f;
        fuseDriver.Basis = new Basis(Vector3.Up, .52f) * new Basis(Vector3.Back, fuseTurn);
        fuseSound -= dt;
        if (fuseSound <= 0)
        {
            Type841_x.Audio?.Method561_A("screw_turn", -8f, fuseClosing ? 1 + .35f * fuseTorque.Value : 1);
            fuseSound = .2f;
        }

        var viewport = GetViewport().GetVisibleRect().Size;
        Vector2 point = Camera.UnprojectPosition(screw.GlobalPosition);
        Control gauge = fuseClosing ? fuseTorque : fuseDial;
        Vector2 margin = gauge.Size / 2 + (fuseClosing ? new Vector2(38, 54) : new Vector2(14, 26));
        if (fuseClosing) point.Y += point.Y > 165 ? -92 : 92;
        point.X = Mathf.Clamp(point.X, margin.X, Mathf.Max(margin.X, viewport.X - margin.X));
        point.Y = Mathf.Clamp(point.Y, margin.Y, Mathf.Max(margin.Y, viewport.Y - margin.Y));
        gauge.Position = point - gauge.Size / 2;
    }
}
