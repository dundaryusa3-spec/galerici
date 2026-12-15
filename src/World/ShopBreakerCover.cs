using Godot;
using Recovered_a;
using Recovered_c;

namespace Recovered_d;

public partial class ShopScene
{
    private Node3D breakerCover;
    private bool breakerCoverMoving;
    private bool BreakerCoverOpen { get; set; }

    private void BuildBreakerCover()
    {
        static StandardMaterial3D Paint(string hex, float metal = 0) => new() {
            AlbedoColor = new Color(hex), Metallic = metal, Roughness = .58f
        };
        static void Block(Node3D parent, Vector3 pos, Vector3 size, Material mat, float angle = 0)
        {
            parent.AddChild(new MeshInstance3D {
                Position = pos, Mesh = new BoxMesh { Size = size },
                Rotation = new(0, 0, angle), MaterialOverride = mat
            });
        }
        static void Round(Node3D parent, Vector3 pos, float radius, float height, Material mat, bool face = false)
        {
            parent.AddChild(new MeshInstance3D {
                Position = pos, Mesh = new CylinderMesh { TopRadius = radius, BottomRadius = radius,
                    Height = height, RadialSegments = 16, Rings = 1 },
                Rotation = new(face ? Mathf.Pi / 2 : 0, 0, 0), MaterialOverride = mat
            });
        }

        var enamel = Paint("35525c");
        var steel = Paint("8696a0", .33f);
        var dark = Paint("18212b");
        var amber = Paint("f6a52b");
        var face = Paint("486873", .15f);

        // Leave the lever its full travel. The fixed rim stops just short of the door.
        breakerCover = new Node3D { Name = "BreakerCover", Position = new(-.5f, 0, .424f) };
        breakerPanel.AddChild(breakerCover);
        for (int sign = -1; sign <= 1; sign += 2)
        {
            Block(breakerPanel, new(.478f * sign, 0, .247f), new(.024f, 1.038f, .294f), enamel);
            Block(breakerPanel, new(0, .509f * sign, .247f), new(.932f, .02f, .294f), enamel);
            Block(breakerPanel, new(-.487f, .32f * sign, .395f), new(.042f, .15f, .054f), dark);
            Round(breakerPanel, new(-.50f, .32f * sign, .424f), .022f, .176f, steel);
            Block(breakerCover, new(.037f, .32f * sign, .011f), new(.074f, .088f, .02f), steel);
        }
        Block(breakerCover, new(.5f, 0, -.008f), new(.972f, 1.024f, .032f), enamel);
        Block(breakerCover, new(.5f, 0, .012f), new(.89f, .944f, .009f), face);
        Block(breakerCover, new(.39f, .36f, .022f), new(.58f, .132f, .012f), amber);
        breakerCover.AddChild(new Label3D {
            Text = "MAIN BREAKER", Position = new(.39f, .36f, .03f), Font = Type1419_p.FontBold,
            FontSize = 52, PixelSize = .00135f, OutlineSize = 0, Modulate = new Color("192733")
        });
        Round(breakerCover, new(.813f, .36f, .024f), .071f, .016f, dark, true);
        Round(breakerCover, new(.813f, .36f, .035f), .053f, .012f, breakerLamp, true);
        for (int i = 0; i < 3; i++)
        {
            var y = -.29f - .05f * i;
            Block(breakerCover, new(.5f, y, .02f), new(.49f, .024f, .008f), dark);
            Block(breakerCover, new(.5f, y + .012f, .028f), new(.5f, .017f, .024f), enamel);
        }

        // The return handle stays close to the hinge, in reach when the door swings out.
        void Grip(float x, float surface, int direction)
        {
            Block(breakerCover, new(x, 0, surface), new(.088f, .285f, .012f), dark);
            for (int sign = -1; sign <= 1; sign += 2)
                Block(breakerCover, new(x, .105f * sign, surface + .027f * direction),
                    new(.052f, .04f, .05f), steel);
            Round(breakerCover, new(x, 0, surface + .046f * direction), .019f, .237f, amber);
        }
        Grip(.878f, .021f, 1);
        Grip(.096f, -.029f, -1);
    }

    private bool TryBreakerCover(Vector2 screen)
    {
        var eye = Camera.ProjectRayOrigin(screen);
        var home = breakerPanel.ToLocal(eye);
        if (home.Z < .3f || home.LengthSquared() > 1.9f * 1.9f) return false;
        var origin = breakerCover.ToLocal(eye);
        var ray = breakerCover.GlobalTransform.Basis.Inverse() * Camera.ProjectRayNormal(screen);
        var end = origin + ray * 3f;
        bool Hit(Vector3 min, Vector3 size) => new Aabb(min, size).IntersectsSegment(origin, end);
        if (!Hit(new(0, -.512f, -.024f), new(.986f, 1.024f, .042f))
            && !Hit(new(.828f, -.145f, .016f), new(.10f, .29f, .074f))
            && !Hit(new(.046f, -.145f, -.097f), new(.10f, .29f, .074f)))
            return false;
        if (breakerCoverMoving) return true;

        bool opening = !BreakerCoverOpen;
        breakerCoverMoving = true;
        BreakerCoverOpen = false;
        Type841_x.Audio?.Method561_A(opening ? "drawer_open" : "drawer_close", -8f, 1.1f);
        var tween = CreateTween();
        tween.TweenProperty(breakerCover, "rotation:y", opening ? Mathf.DegToRad(-120) : 0f, .48)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenCallback(Callable.From(() => {
            breakerCoverMoving = false;
            BreakerCoverOpen = opening;
            if (!opening) Type841_x.Audio?.Method561_A("pry_click", -9f, .85f);
        }));
        return true;
    }
}
