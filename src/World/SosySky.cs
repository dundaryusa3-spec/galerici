using Godot;

namespace Recovered_d;

public partial class ShopScene
{
    private ShaderMaterial sosySky;

    private void UpdateSosySky(float minute, float rain, float lightning)
    {
        if (Game == null || IsLoft) return;
        if (sosySky == null)
        {
            // Bake the cloud detail once. Both layers sample the same small tile.
            using var noise = new FastNoiseLite {
                Seed = 741, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth,
                Frequency = 0.026f, FractalOctaves = 5, FractalGain = 0.49f
            };
            using var clouds = noise.GetSeamlessImage(256, 256);
            clouds.GenerateMipmaps();
            sosySky = new ShaderMaterial { Shader = new Shader { Code = SosySkyCode } };
            sosySky.SetShaderParameter("cloud_map", ImageTexture.CreateFromImage(clouds));
            field18070_A.Sky = new Sky {
                SkyMaterial = sosySky,
                ProcessMode = Sky.ProcessModeEnum.Incremental,
                RadianceSize = Sky.RadianceSizeEnum.Size32
            };
            // Keep the shop's existing ambient and directional lighting independent
            // of the moving sky, without filtering dynamic reflections on mobile.
            field18070_A.ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled;
            field18070_A.BackgroundMode = Godot.Environment.BGMode.Sky;
        }

        float phase = (minute - 360f) * Mathf.Pi / 720f;
        sosySky.SetShaderParameter("orbit", new Vector4(Mathf.Cos(phase), Mathf.Sin(phase),
            Mathf.Clamp(rain, 0f, 1f), Mathf.Clamp(lightning, 0f, 1f)));
    }

    private const string SosySkyCode = """
        shader_type sky;

        uniform sampler2D cloud_map : repeat_enable, filter_linear_mipmap;
        uniform vec4 orbit;

        // Project the dome onto a disc so points stay fixed as the camera turns.
        float stars(vec3 ray) {
            vec2 tile = ray.xz * (48.0 / (1.0 + max(ray.y, 0.0)));
            vec3 seed = fract(floor(tile).xyx * vec3(0.1031, 0.11369, 0.13787));
            seed += dot(seed, seed.yzx + 19.19);
            vec3 rnd = fract((seed.xxy + seed.yzz) * seed.zyx);
            vec2 offset = fract(tile) - 0.12 - 0.76 * rnd.xy;
            float d = dot(offset, offset);
            float light = smoothstep(0.77, 1.0, rnd.z);
            float core = 1.0 - smoothstep(0.0, 0.003 + 0.009 * light, d);
            return light * (core + 0.09 / (1.0 + 60.0 * d));
        }

        void sky() {
            vec3 ray = EYEDIR;
            float height = max(ray.y, 0.0);
            float day = smoothstep(-0.18, 0.24, orbit.y);
            float dusk = 1.0 - smoothstep(0.01, 0.43, abs(orbit.y));
            float rain = orbit.z;
            vec3 horizon = mix(vec3(0.14, 0.16, 0.32), vec3(0.91, 0.92, 0.96), day);
            vec3 zenith = mix(vec3(0.035, 0.078, 0.195), vec3(0.05, 0.32, 0.79), day);
            horizon = mix(horizon, vec3(1.4, 0.46, 0.17), dusk);
            zenith = mix(zenith, vec3(0.09, 0.11, 0.32), dusk);
            vec3 sky_color = mix(zenith, horizon, exp2(-5.3 * height));
            if (!AT_CUBEMAP_PASS) {
                // Negative Z is the open view over the service yard.
                vec3 sun = vec3(orbit.x, 0.58 * orbit.y, -0.815 * orbit.y);
                vec3 moon = vec3(-orbit.x, -0.335 * orbit.y, 0.9422 * orbit.y);
                float solar = length(ray - sun);
                float lunar = length(ray - moon);
                vec3 warm = mix(vec3(1.0, 0.91, 0.67), vec3(1.0, 0.44, 0.16), dusk);
                sky_color += warm * (0.65 * exp2(-4.0 * solar) + 1.25 * exp2(-22.0 * solar)) * day;
                sky_color += vec3(3.0, 2.7, 1.9) * (1.0 - smoothstep(0.050, 0.054, solar)) * day;
                if (day < 1.0) {
                    sky_color += vec3(0.70, 0.87, 1.0) * stars(ray) * (1.0 - day) * smoothstep(0.0, 0.20, height);
                    sky_color += vec3(0.26, 0.49, 0.91) * exp2(-13.0 * lunar) * (1.0 - day);
                    float relief = texture(cloud_map, (ray.xy - moon.xy) * 2.8).r;
                    vec3 pearl = vec3(1.12, 1.31, 1.48) * (0.70 + relief * 0.58);
                    sky_color = mix(sky_color, pearl, (1.0 - smoothstep(0.052, 0.055, lunar)) * (1.0 - day));
                }

                // A low cumulus layer and high streaks drift at different speeds.
                vec2 uv = ray.xz * (0.175 / (height + 0.23));
                vec2 wind = vec2(6.0, 2.0) * (TIME / 3600.0);
                float broad = texture(cloud_map, uv + wind).r;
                float streak = texture(cloud_map, uv * vec2(0.85, 2.4) + wind * 1.5).r;
                float veil = smoothstep(0.43, 0.86, streak);
                float density = broad + 0.16 * (streak - 0.5) + 0.20 * rain;
                float bank = smoothstep(0.50, 0.62, density);
                float upper = texture(cloud_map, uv * 0.95 + wind).r;
                float rim = 1.0 - smoothstep(0.44, 0.78, upper);
                vec3 shade = mix(vec3(0.072, 0.11, 0.24), vec3(0.80, 0.85, 0.98), day);
                shade = mix(shade, vec3(0.35, 0.16, 0.28), dusk);
                vec3 edge = mix(vec3(0.18, 0.24, 0.40), warm * 1.33, day);
                edge += vec3(0.32, 0.46, 0.70) * exp2(-8.0 * lunar) * (1.0 - day);
                vec3 cloud = mix(shade, edge, rim);
                float coverage = 0.23 * veil + bank * (0.55 + 0.32 * day);
                coverage *= smoothstep(0.0, 0.14, height);
                coverage *= 0.13 + 0.87 * smoothstep(0.065, 0.21, min(lunar, solar));
                sky_color = mix(sky_color, cloud, min(coverage, 1.0));
                vec3 storm = vec3(0.58, 0.68, 0.84) * dot(sky_color, vec3(0.30, 0.53, 0.17));
                sky_color = mix(sky_color, storm, 0.82 * rain);
                sky_color += vec3(0.48, 0.58, 0.82) * orbit.w;
            }
            COLOR = sky_color;
        }
        """;
}
