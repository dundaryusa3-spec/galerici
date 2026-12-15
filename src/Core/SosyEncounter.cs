using System.Collections.Generic;
using Godot;
using Recovered_C;
using Recovered_L;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_a;

public partial class GameRoot
{
    // One wall-clock timer shared between the shop and bench. Fast-forwarding
    // orders cannot cost the player any of their sixty seconds.
    private Type1218_G outageSim;
    private ulong previousTick;
    private float attackTime;
    private CanvasLayer lostSignal;
    private ColorRect curtain;
    private Camera3D returnCamera;
    private ProcessModeEnum worldMode, hudMode;
    private readonly List<CanvasLayer> hiddenLayers = new();
    private readonly List<Node3D> hiddenRooms = new();
    private bool shopWasVisible;
    internal float OutageSeconds { get; private set; }

    private bool UpdateBlackoutThreat(float dt)
    {
        var sim = Type841_x.Sim;
        var shop = Type841_x.Shop;
        if (lostSignal != null)
        {
            if (attackTime < 4.05f)
            {
                attackTime += Mathf.Min(.1f, dt);
                shop.PlayIntrusion(attackTime, dt);
                curtain.Color = new Color(.015f, .018f, .025f, Mathf.SmoothStep(3.74f, 4.04f, attackTime));
                if (attackTime >= 4.05f) ShowRetry();
            }
            return true;
        }
        if (sim != outageSim || !sim.OutageNow || !sim.DayActive || shop == null)
        {
            outageSim = sim;
            OutageSeconds = 0;
            previousTick = 0;
            return false;
        }
        if (Transitioning || field7608_a || sim.IsPaused || Type1553_c.Showing ||
            Type1422_Q.AnyOpen || !shop.ReadyForIntrusion)
        {
            previousTick = 0;
            return false;
        }
        ulong now = Time.GetTicksMsec();
        if (previousTick != 0 && now - previousTick < 2000)
            OutageSeconds += (now - previousTick) * .001f;
        previousTick = now;
        if (OutageSeconds <= 60f) return false;

        // Freeze the live repair without saving, closing or re-queuing it.
        Transitioning = true;
        sim.Method12160_ar();
        attackTime = 0;
        returnCamera = GetViewport().GetCamera3D();
        worldMode = WorldRoot.ProcessMode;
        hudMode = HudLayer.ProcessMode;
        WorldRoot.ProcessMode = HudLayer.ProcessMode = ProcessModeEnum.Disabled;
        shopWasVisible = shop.Visible;
        foreach (Node child in WorldRoot.GetChildren())
        {
            if (child is Node3D room && room != shop && room.Visible)
            {
                hiddenRooms.Add(room);
                room.Visible = false;
            }
        }
        foreach (var item in FindChildren("*", "CanvasLayer", true, false))
        {
            if (item is CanvasLayer layer && layer.Visible && !(layer.Name == "BlackoutVHS" && shop.IsAncestorOf(layer)))
            {
                hiddenLayers.Add(layer);
                layer.Visible = false;
            }
        }
        lostSignal = new CanvasLayer { Name = "LostSignal", Layer = 95 };
        AddChild(lostSignal);
        curtain = Type1419_p.Method14083_A(new ColorRect {
            Color = Colors.Transparent, MouseFilter = Control.MouseFilterEnum.Stop
        });
        lostSignal.AddChild(curtain);
        shop.BeginIntrusion();
        return true;
    }

    private void ShowRetry()
    {
        var center = Type1419_p.Method14083_A(new CenterContainer());
        curtain.AddChild(center);
        var stack = new VBoxContainer();
        stack.AddThemeConstantOverride("separation", 22);
        center.AddChild(stack);
        stack.AddChild(Type1419_p.Method14071_A("YOU DIED", 74, new Color("ee5140"), true, HorizontalAlignment.Center, true));
        stack.AddChild(Type1419_p.Method14071_A("REC   00:01:00    /    SIGNAL LOST", 24, new Color("afaeb2"), true, HorizontalAlignment.Center));
        var retry = Type1419_p.Method14075_A("Try again", BtnStyle.Yellow, 28, RetryOutage);
        stack.AddChild(retry);
    }

    private void RetryOutage()
    {
        if (lostSignal == null) return;
        var shop = Type841_x.Shop;
        shop.EndIntrusion(shopWasVisible);
        foreach (var node in hiddenRooms)
            if (IsInstanceValid(node)) node.Visible = true;
        foreach (var layer in hiddenLayers)
            if (IsInstanceValid(layer)) layer.Visible = true;
        hiddenRooms.Clear();
        hiddenLayers.Clear();
        if (IsInstanceValid(returnCamera)) returnCamera.MakeCurrent();
        WorldRoot.ProcessMode = worldMode;
        HudLayer.ProcessMode = hudMode;
        Type841_x.Sim.Method12161_aS();
        lostSignal.QueueFree();
        lostSignal = null;
        previousTick = 0;
        OutageSeconds = 0;
        Transitioning = false;
    }
}
