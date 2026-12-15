using System;
using Godot;
using Recovered_B;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public partial class ShopHud
{
    private Control pauseBar;
    private SlideTarget clockSwipe, walletSwipe, pauseSwipe, newsSwipe;

    private void AddPauseBar(Control bar)
    {
        pauseBar = bar;
        Type2049_R.Method17852_A(bar, 0, 0, 28, 100);
        AddChild(bar);
        bar.Scale = Vector2.One * Type1419_p.GameplayButtonScale;
    }

    private void BuildHudSwipes()
    {
        clockSwipe = new SlideTarget(this, "Clock", point => {
            if (field16976_A.Sign.GetGlobalRect().Grow(5).HasPoint(point)) Method17641_d();
        });
        walletSwipe = new SlideTarget(this, "Cash", _ => field16980_A.Method18037_A());
        newsSwipe = new SlideTarget(this, "Payment", _ => Method17644_e());
        pauseSwipe = new SlideTarget(this, "Pause", point => {
            if (field16978_A != null && field16978_A.GetGlobalRect().HasPoint(point))
                field16978_A.Method14243_A();
            else if (field16979_a != null && CameraButtonShown && field16979_a.GetGlobalRect().HasPoint(point))
                field16979_a.Method14243_A();
            else if (field16977_A.GetGlobalRect().Grow(4).HasPoint(point))
                Method17640_A(point.X < field16977_A.GetGlobalRect().GetCenter().X ? 0 : 1, true);
        });
    }

    private void UpdateHudSwipes()
    {
        if (clockSwipe == null) return;
        // Wallet hover animations set an absolute pivot. Its right-edge
        // ratio already provides the entire pivot at the compact scale.
        field16980_A.PivotOffset = Vector2.Zero;
        var clock = field16975_A.GetGlobalRect();
        var wallet = field16980_A.GetGlobalRect();
        var news = field16981_A.Method13925_A();
        var controls = field16977_A.GetGlobalRect();
        if (field16978_A != null) controls = controls.Merge(field16978_A.GetGlobalRect());
        if (field16979_a != null && CameraButtonShown) controls = controls.Merge(field16979_a.GetGlobalRect());
        clockSwipe.Place(clock, clock.Position.X + 48);
        pauseSwipe.Place(controls.Grow(4), clock.End.X - 48);
        walletSwipe.Place(wallet, wallet.End.X - 48);
        newsSwipe.Place(news ?? new Rect2(), Size.X * .5f);
    }

    // Gesture rectangles follow the actual canvas bounds. A tap is dispatched
    // only on release, so sliding the cash card never also opens the ledger.
    private sealed class SlideTarget : Control
    {
        private readonly Action<Vector2> tap;
        private readonly ShopHud owner;
        private Vector2 origin;
        private int? pointer;
        private bool moving, collapsed;
        public float Fold { get; private set; }

        public SlideTarget(ShopHud hud, string id, Action<Vector2> onTap)
        {
            Name = id + "Gesture";
            owner = hud;
            tap = onTap;
            MouseFilter = MouseFilterEnum.Stop;
            GuiInput += Handle;
            Draw += DrawGrip;
            VisibilityChanged += () => pointer = null;
            hud.AddChild(this);
        }

        public void Place(Rect2 open, float gripCenter)
        {
            Visible = open.HasArea() || collapsed;
            if (!Visible) return;
            if (collapsed)
            {
                float x = Mathf.Clamp(gripCenter - owner.GlobalPosition.X, 41, owner.Size.X - 41);
                Position = new Vector2(x - 41, Type976_p.SafeTop + 3);
                Size = new Vector2(82, 42);
            }
            else
            {
                Position = open.Position - owner.GlobalPosition;
                Size = open.Size;
            }
        }

        private void DrawGrip()
        {
            if (!collapsed) return;
            DrawLine(new Vector2(15, 12), new Vector2(67, 12), new Color("172134dc"), 14, true);
            DrawLine(new Vector2(22, 12), new Vector2(60, 12), new Color("f4d78c"), 4, true);
        }

        private void Handle(InputEvent e)
        {
            if (!owner.Interactive || moving) return;
            int id;
            bool down, cancel;
            Vector2 pos;
            if (e is InputEventScreenTouch touch)
            {
                id = touch.Index;
                down = touch.Pressed;
                cancel = touch.Canceled;
                pos = touch.Position;
            }
            else if (e is InputEventMouseButton mouse && mouse.ButtonIndex == MouseButton.Left)
            {
                id = -1;
                down = mouse.Pressed;
                cancel = mouse.Canceled;
                pos = mouse.Position;
            }
            else return;
            if (pointer.HasValue && pointer != id) return;
            if (cancel) { pointer = null; return; }
            Vector2 global = GetGlobalTransform() * pos;
            if (down)
            {
                pointer = id;
                origin = global;
                AcceptEvent();
                return;
            }
            if (pointer != id) return;
            pointer = null;
            AcceptEvent();
            Vector2 movement = global - origin;
            float vertical = collapsed ? movement.Y : -movement.Y;
            if (vertical >= 17 && vertical > Mathf.Abs(movement.X) * .78f)
            {
                moving = true;
                collapsed = !collapsed;
                QueueRedraw();
                Type841_x.Audio?.Method561_A("paper_rustle", -10f);
                var tween = CreateTween().SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
                tween.TweenMethod(Callable.From<float>(v => {
                    Fold = v;
                    owner.Method17628_B();
                }), Fold, collapsed ? 1f : 0f, .25f);
                tween.TweenCallback(Callable.From(() => moving = false));
            }
            else if (!collapsed && movement.LengthSquared() < 14 * 14 && GetGlobalRect().HasPoint(global))
                tap(global);
        }
    }
}
