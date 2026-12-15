using Godot;
using Recovered_a;
using Recovered_c;

namespace Recovered_d;

// One pass over the 3D image only. The normal shop HUD and touch controls
// are drawn later and remain sharp even when the tape loses tracking.
internal sealed class SosyBlackout
{
    private const string Tape = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D frame : hint_screen_texture, repeat_disable, filter_linear;
        uniform float age = 0.0;
        float hash(vec2 p) {
            vec3 v = fract(p.xyx * vec3(0.1031, 0.1030, 0.0973));
            v += dot(v, v.yzx + 33.33);
            return fract((v.x + v.y) * v.z);
        }
        void fragment() {
            float tick = floor(TIME * 24.0);
            float row = floor(SCREEN_UV.y * 480.0);
            float flutter = hash(vec2(row, tick)) - 0.5;
            float burst = 1.0 - smoothstep(0.03, 0.85, age);
            float band = 1.0 - smoothstep(0.0, 0.047, abs(SCREEN_UV.y - (fract(TIME * 0.18) * 1.22 - 0.1)));
            float edge = smoothstep(0.978, 1.0, SCREEN_UV.y);
            vec2 uv = SCREEN_UV;
            uv.x += flutter * (0.00073 + 0.005 * band + 0.029 * edge + 0.05 * burst);
            uv.x += 0.002 * band + burst * sin(row * 0.04 + tick) * 0.013;
            vec2 shift = vec2(0.0012 + 0.001 * band + 0.005 * burst, 0.0);
            vec3 rgb = vec3(texture(frame, uv + shift).r, texture(frame, uv).g, texture(frame, uv - shift).b);
            float gray = dot(rgb, vec3(0.299, 0.587, 0.114));
            rgb = mix(rgb, gray * vec3(0.64, 0.85, 1.24), 0.36);
            vec2 xy = SCREEN_UV * 2.0 - 1.0;
            float vignette = 1.0 - 0.49 * smoothstep(0.21, 1.87, dot(xy,xy));
            float scan = 0.949 + 0.051 * cos(SCREEN_UV.y * 1507.96);
            float noise = hash(floor(SCREEN_UV * vec2(830.0,480.0)) + tick) - 0.5;
            float grain = noise * (0.045 + 0.055 * band + 0.22 * edge + 0.33 * burst);
            COLOR = vec4(rgb * scan * vignette + vec3(0.003,0.008,0.018) + grain, 1.0);
        }
        """;

    private readonly CanvasLayer overlay;
    private readonly ShaderMaterial material;
    private readonly SpotLight3D beam;
    private int? tapId;
    private Vector2 tapStart;
    private ulong tapTime;
    public bool Lit => beam.Visible;
    private readonly Label counter;
    private readonly Control led;
    private float elapsed;
    private int seconds = -1;

    public string ButtonText => beam.Visible ? "Flashlight: On" : "Flashlight: Off";

    public SosyBlackout(Node parent, Camera3D camera, bool bench = false)
    {
        beam = new SpotLight3D
        {
            Name = "Flashlight", Visible = false, LightColor = new Color("fff0d2"),
            Position = bench ? new Vector3(.012f,-.01f,0) : new Vector3(.055f,-.04f,0),
            LightEnergy = bench ? 1.45f : 4.5f, SpotRange = bench ? 1.55f : 8f,
            SpotAngle = bench ? 17f : 22f, SpotAngleAttenuation = .78f,
            SpotAttenuation = bench ? .38f : .82f, LightSpecular = .22f,
            ShadowEnabled = false
        };
        camera.AddChild(beam);
        overlay = new CanvasLayer { Name = "BlackoutVHS", Layer = 4, Visible = false };
        parent.AddChild(overlay);
        material = new ShaderMaterial { Shader = new Shader { Code = Tape } };
        overlay.AddChild(Type1419_p.Method14083_A(new ColorRect {
            Material = material, MouseFilter = Control.MouseFilterEnum.Ignore
        }));

        var recording = new Control {
            AnchorLeft = .5f, AnchorRight = .5f, AnchorTop = 1, AnchorBottom = 1,
            OffsetLeft = -101, OffsetRight = 101, OffsetTop = bench ? -125 : -82,
            OffsetBottom = bench ? -84 : -41, MouseFilter = Control.MouseFilterEnum.Ignore
        };
        overlay.AddChild(recording);
        led = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        led.Draw += () => led.DrawCircle(new Vector2(10,20), 8, new Color("ff4339"), true, -1, true);
        recording.AddChild(led);
        Label Stamp(string text, float x)
        {
            var label = Type1419_p.Method14071_A(text, 25, new Color("f6f4e8"), true);
            label.Position = new Vector2(x,0);
            label.Size = new Vector2(120,40);
            label.AddThemeConstantOverride("outline_size",4);
            label.AddThemeColorOverride("font_outline_color",new Color("080e1cb0"));
            recording.AddChild(label);
            return label;
        }
        Stamp("REC", 27);
        counter = Stamp("00:00:00", 86);
    }

    // Only capture an unclaimed tap. Dragging still reaches camera controls.
    public bool CenterTap(InputEvent e, Vector2 size)
    {
        if (!overlay.Visible || Type1422_Q.AnyOpen) return false;
        int id;
        Vector2 pos;
        bool down, canceled;
        switch (e)
        {
            case InputEventScreenTouch touch:
                id = touch.Index; pos = touch.Position; down = touch.Pressed; canceled = touch.Canceled;
                break;
            case InputEventMouseButton mouse when mouse.ButtonIndex == MouseButton.Left:
                id = -1; pos = mouse.Position; down = mouse.Pressed; canceled = mouse.Canceled;
                break;
            case InputEventScreenDrag drag when tapId == drag.Index:
                if (tapStart.DistanceTo(drag.Position) > 19) tapId = null;
                return false;
            case InputEventMouseMotion motion when tapId == -1:
                if (tapStart.DistanceTo(motion.Position) > 19) tapId = null;
                return false;
            default: return false;
        }
        if (down)
        {
            var offset = (pos - size * .5f) / size;
            if (Mathf.Abs(offset.X) > .145f || Mathf.Abs(offset.Y) > .19f) return false;
            if (e.Device != InputEvent.DeviceIdEmulation)
            {
                tapId = id;
                tapStart = pos;
                tapTime = Time.GetTicksMsec();
            }
            return true;
        }
        if (id != tapId) return false;
        tapId = null;
        if (!canceled && Time.GetTicksMsec()-tapTime <= 450 && pos.DistanceTo(tapStart) <= 19) Toggle();
        return true;
    }

    public void Toggle()
    {
        if (!overlay.Visible) return;
        beam.Visible = !beam.Visible;
        Type841_x.Audio?.Method561_A("pry_click", -8f, beam.Visible ? 1.17f : .85f);
    }

    public void Update(bool active, float delta)
    {
        if (!active && !overlay.Visible) return;
        if (!active)
        {
            overlay.Visible = beam.Visible = false;
            elapsed = 0;
            seconds = -1;
            tapId = null;
            return;
        }
        overlay.Visible = true;
        if (elapsed < 1.2f || seconds < 0) material.SetShaderParameter("age", elapsed);
        float tapeTime = Type841_x.Root?.OutageSeconds ?? elapsed;
        led.Visible = elapsed % 1f < .68f;
        if ((int)tapeTime != seconds)
        {
            seconds = (int)tapeTime;
            counter.Modulate = seconds >= 50 ? new Color("ff685c") : Colors.White;
            counter.Text = $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
        elapsed += delta;
    }
}
