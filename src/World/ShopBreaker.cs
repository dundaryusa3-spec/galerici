using Godot;
using Recovered_a;
using Recovered_c;

namespace Recovered_d;

public partial class ShopScene
{
    private Node3D breakerPanel, breakerLever, fuseHolder, fuseCore, burntLink, intactLink;
    private Label3D breakerDisplay, fuseCaption;
    private StandardMaterial3D breakerLamp, fuseCeramic;
    private bool? lastTrip, lastFault;
    private float switchBounce;

    private void BuildBreaker()
    {
        breakerPanel = new Node3D { Name = "BreakerPanel", Position = new(2.25f, 1.38f, -4.57f) };
        AddChild(breakerPanel);

        static StandardMaterial3D Paint(string hex, float metal = 0) => new() {
            AlbedoColor = new Color(hex), Metallic = metal, Roughness = .58f
        };
        static void Block(Node3D parent, Vector3 pos, Vector3 size, Material mat, float angle = 0)
        {
            parent.AddChild(new MeshInstance3D {
                Mesh = new BoxMesh { Size = size }, Position = pos,
                Rotation = new(0, 0, angle), MaterialOverride = mat
            });
        }
        static void Round(Node3D parent, Vector3 pos, float radius, float height, Material mat, Vector3 rotation = default)
        {
            parent.AddChild(new MeshInstance3D {
                Mesh = new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = height,
                    RadialSegments = 12, Rings = 1 },
                Position = pos, Rotation = rotation, MaterialOverride = mat
            });
        }
        Label3D Print(Vector3 pos, string text, float scale, string hex)
        {
            var label = new Label3D { Text = text, Position = pos, Font = Type1419_p.FontBold,
                FontSize = 52, PixelSize = scale, OutlineSize = 0, Modulate = new Color(hex) };
            breakerPanel.AddChild(label);
            return label;
        }
        var steel = Paint("8696a0", .33f);
        var ivory = Paint("e5deca");
        var enamel = Paint("35525c");
        var dark = Paint("18212b");
        var charcoal = Paint("39434b");
        var amber = Paint("f6a52b");
        var brass = Paint("d2944f", .42f);
        var face = new Vector3(Mathf.Pi / 2, 0, 0);

        // Weather cap, recessed gasket, faceplate and two conduit glands.
        Block(breakerPanel, new(0, 0, .05f), new(.98f, 1.10f, .10f), enamel);
        Block(breakerPanel, new(0, 0, .10f), new(.95f, 1.07f, .025f), dark);
        Block(breakerPanel, new(0, 0, .12f), new(.93f, 1.05f, .03f), ivory);
        Block(breakerPanel, new(0, .56f, .14f), new(1.06f, .04f, .28f), enamel);
        Block(breakerPanel, new(0, .54f, .27f), new(1.06f, .035f, .02f), steel);
        for (int side = -1; side <= 1; side += 2)
        {
            Round(breakerPanel, new(.24f * side, -.96f, .056f), .032f, .84f, steel);
            Round(breakerPanel, new(.24f * side, -.58f, .056f), .048f, .08f, charcoal);
            for (int row = -1; row <= 1; row += 2)
            {
                var center = new Vector3(.427f * side, .481f * row, .14f);
                Round(breakerPanel, center, .018f, .012f, steel, face);
                Block(breakerPanel, center + new Vector3(0, 0, .007f), new(.026f,.005f,.003f), dark, row * .6f);
            }
            Block(breakerPanel, new(.21f * side, 0, .147f), new(.4f, .59f, .032f), enamel);
            Block(breakerPanel, new(.21f * side, 0, .166f), new(.35f, .55f, .018f), dark);
            Block(breakerPanel, new(.21f * side, -.37f, .14f), new(.39f, .105f, .015f), charcoal);
            var caption = Print(new(.21f * side, -.37f, .15f), side < 0 ? "MAIN" : "FUSE", .0015f, "ffefcb");
            if (side > 0) fuseCaption = caption;
        }
        Block(breakerPanel, new(-.13f, .392f, .14f), new(.56f, .124f, .014f), amber);
        Print(new(-.13f, .392f, .15f), "MAIN BREAKER", .00135f, "192733");
        breakerLamp = Paint("74eda7");
        breakerLamp.EmissionEnabled = true;
        Block(breakerPanel, new(.295f, .392f, .146f), new(.245f, .124f, .025f), breakerLamp);
        Block(breakerPanel, new(.295f, .392f, .16f), new(.22f, .1f, .015f), dark);
        breakerDisplay = Print(new(.295f, .392f, .17f), "", .00136f, "74eda7");

        // Hinged toggle with a transverse axle and ribbed grip.
        Print(new(-.21f, .215f, .178f), "I   ON", .00122f, "c4ecc8");
        Print(new(-.21f, -.215f, .178f), "O   OFF", .00122f, "f7d599");
        breakerLever = new Node3D { Name = "MainSwitch", Position = new(-.21f, 0, .193f) };
        breakerPanel.AddChild(breakerLever);
        Round(breakerLever, Vector3.Zero, .047f, .34f, steel, new(0, 0, Mathf.Pi / 2));
        Block(breakerLever, new(0, 0, .07f), new(.17f, .075f, .15f), charcoal);
        Block(breakerLever, new(0, 0, .15f), new(.29f, .11f, .08f), amber);
        for (int i = -1; i <= 1; i++)
            Block(breakerLever, new(0, i * .022f, .19f), new(.21f, .009f, .01f), charcoal);

        // Replaceable cartridge, copper contacts and slotted fasteners.
        fuseHolder = new Node3D { Name = "Fuse", Position = new(.21f, 0, .19f) };
        breakerPanel.AddChild(fuseHolder);
        fuseCore = new Node3D { Name = "Cartridge" };
        fuseHolder.AddChild(fuseCore);
        fuseCeramic = Paint("f7eaca");
        Round(fuseCore, Vector3.Zero, .078f, .235f, fuseCeramic);
        for (int side = -1; side <= 1; side += 2)
        {
            Block(fuseHolder, new(0, side * .179f, 0), new(.17f, .152f, .042f), brass);
            Round(fuseCore, new(0, side * .142f, 0), .085f, .067f, brass);
            var screw = new Node3D { Position = new(0, side * .218f, .026f) };
            fuseHolder.AddChild(screw);
            Round(screw, Vector3.Zero, .032f, .024f, steel, face);
            Block(screw, new(0, 0, .013f), new(.05f, .009f, .005f), dark, .6f);
            int index = side > 0 ? 0 : 1;
            screw.Name = side > 0 ? "UpperTerminal" : "LowerTerminal";
            fuseScrews[index] = screw;
            fuseRings[index] = Paint("f6a52b");
            fuseRings[index].EmissionEnabled = true;
            screw.AddChild(new MeshInstance3D {
                Mesh = new TorusMesh { InnerRadius = .037f, OuterRadius = .047f, Rings = 24, RingSegments = 6 },
                MaterialOverride = fuseRings[index], Rotation = face, Position = new(0, 0, .009f)
            });
        }
        intactLink = new Node3D();
        burntLink = new Node3D();
        fuseCore.AddChild(intactLink);
        fuseCore.AddChild(burntLink);
        Block(intactLink, new(0, 0, .079f), new(.019f, .22f, .009f), brass);
        for (int sign = -1; sign <= 1; sign += 2)
        {
            Block(burntLink, new(0, .082f * sign, .079f), new(.019f, .056f, .009f), breakerLamp);
            Block(burntLink, new(.018f * sign, .04f * sign, .08f), new(.019f, .06f, .009f), breakerLamp, .81f);
        }
        BuildBreakerCover();
        BuildFuseGame();
        UpdateBreaker(0);
    }

    // Hit-test the physical face in its own space, independent of resolution or camera pitch.
    private int BreakerTarget(Vector2 screen, out float height)
    {
        height = 0;
        var origin = breakerPanel.ToLocal(Camera.ProjectRayOrigin(screen));
        if (origin.Z < .3f || origin.LengthSquared() > 1.9f * 1.9f) return 0;
        var ray = breakerPanel.GlobalTransform.Basis.Inverse() * Camera.ProjectRayNormal(screen);
        if (ray.Z >= -.001f) return 0;
        var hit = origin + ray * ((.25f - origin.Z) / ray.Z);
        if (Mathf.Abs(hit.Y) > .43f || Mathf.Abs(hit.X) > .46f) return 0;
        height = hit.Y;
        return hit.X < 0 ? -1 : 1;
    }

    private bool TryBreaker(InputEvent e)
    {
        if (breakerPanel == null || !WalkAllowed) return false;
        if (fusePointer.HasValue && CaptureFusePointer(e))
        {
            GetViewport().SetInputAsHandled();
            return true;
        }

        int pointer;
        Vector2 screen;
        if (e is InputEventScreenTouch { Pressed: true, Canceled: false } touch)
        {
            pointer = touch.Index;
            screen = touch.Position;
        }
        else if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } mouse)
        {
            pointer = -1;
            screen = mouse.Position;
        }
        else return false;

        if (TryBreakerCover(screen))
        {
            CancelFuseTurn();
            GetViewport().SetInputAsHandled();
            return true;
        }
        if (!BreakerCoverOpen || !Game.OutageNow) return false;
        int target = BreakerTarget(screen, out float height);
        if (target == 0) return false;
        if (target < 0)
        {
            if (Game.ResetBreaker())
            {
                Type841_x.Audio?.Method561_A("part_snap", -5f, .86f);
                if (!Game.OutageNow) Type841_x.Audio?.Method561_A("power_on", -9f);
            }
            else
            {
                switchBounce = .22f;
                Type841_x.Audio?.Method561_A("pry_click", -6f, .74f);
            }
        }
        else if (Game.BreakerNeedsRepair && !fusePointer.HasValue)
            BeginFuseTurn(height, pointer, screen);

        GetViewport().SetInputAsHandled();
        return true;
    }

    private void UpdateBreaker(float dt)
    {
        if (breakerPanel == null || Game == null) return;
        bool tripped = Game.OutageNow;
        bool fault = Game.BreakerNeedsRepair;
        if (lastTrip == false && tripped) Type841_x.Audio?.Method561_A("power_down", -9f);
        if (lastTrip != tripped || lastFault != fault)
        {
            var light = new Color(fault ? "ff5340" : tripped ? "ffc550" : "74eda7");
            breakerLamp.AlbedoColor = breakerLamp.Emission = breakerDisplay.Modulate = light;
            breakerDisplay.Text = fault ? "FAULT" : tripped ? "OFF" : "ON";
            ResetFuseGame(fault);
        }
        if (fault) UpdateFuseGame(dt);
        breakerLamp.EmissionEnergyMultiplier = fault ? .85f + .5f * Mathf.Sin(streetTime * 6) : .45f;
        switchBounce = Mathf.Max(0, switchBounce - dt);
        float angle = tripped ? .84f - .42f * Mathf.Sin(Mathf.Pi * switchBounce / .22f) : -.84f;
        if (lastTrip.HasValue) angle = Mathf.MoveToward(breakerLever.Rotation.X, angle, 11 * dt);
        breakerLever.Rotation = new(angle, 0, 0);
        lastTrip = tripped;
        lastFault = fault;
    }
}
