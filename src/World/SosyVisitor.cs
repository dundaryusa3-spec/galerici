using System.Collections.Generic;
using Godot;

namespace Recovered_d;

// The Bellkeeper. Each rigid part is a single batch, including its differently
// coloured facets. All dimensions are in metres, with the floor at local Y=0.
internal sealed class SosyVisitor
{
    private const string Porcelain = """
        shader_type spatial;
        render_mode specular_disabled, diffuse_lambert;
        void fragment() {
            vec3 n = normalize(NORMAL);
            float rim = pow(1.0 - clamp(dot(n,VIEW),0.0,1.0), 2.6);
            float sky = max(0.0,dot(n,normalize(vec3(-0.56,0.76,0.42))));
            // The last vertex channel distinguishes cold surfaces, recesses and hot glass.
            vec3 base = COLOR.rgb;
            vec3 tint = base * (0.43 + 0.54*sky);
            tint += vec3(0.16,0.29,0.39) * rim * COLOR.a;
            if (COLOR.a < 0.1) tint = base;
            ALBEDO = base * 0.16;
            EMISSION = OUTPUT_IS_SRGB ? tint : pow(tint,vec3(2.2));
            ROUGHNESS = 1.0;
        }
        """;

    private static readonly Color Cloth = new("202A3C"), Fold = new("384761"), Skin = new("536172"),
        Mask = new("B8B9A7"), Edge = new("7E8989"), Ivory = new("DED7B6"),
        Hollow = new("080A13", .14f), Iris = new("FF9D37", 0f), Spark = new("FFF6BD", 0f);
    private readonly ShaderMaterial finish = new() { Shader = new Shader { Code = Porcelain } };
    private readonly Node3D torso, head, jaw;
    private readonly Node3D[] thigh = new Node3D[2], shin = new Node3D[2], foot = new Node3D[2],
        upper = new Node3D[2], forearm = new Node3D[2], hand = new Node3D[2], claws = new Node3D[2];

    public Node3D Body { get; } = new() { Name = "Bellkeeper" };
    public Vector3 Face => head.ToGlobal(new Vector3(0, -.035f, -.155f));

    public SosyVisitor(Node3D parent)
    {
        parent.AddChild(Body);
        var trunk = new Shape();
        trunk.Oval(new(0,.19f,.05f), new(.159f,.31f,.123f), Cloth);
        trunk.Oval(new(0,.50f,.044f), new(.255f,.31f,.17f), Cloth);
        trunk.Oval(new(0,.65f,.028f), new(.345f,.17f,.176f), Fold);
        trunk.Oval(new(0,.655f,-.02f), new(.295f,.19f,.205f), Cloth);
        trunk.Shaft(new(0,.15f,-.084f), new(0,.58f,-.156f), .017f,.029f, Skin);
        for (int s = -1; s <= 1; s += 2)
        {
            trunk.Shaft(new(.32f*s,.665f,0), new(.04f*s,.43f,-.153f), .076f,.022f, Fold);
            for (int i = 0; i < 4; i++)
            {
                float x = (.205f-.016f*i)*s, y = .47f-.07f*i;
                trunk.Shaft(new(x,y,.008f), new(.009f*s,y-.063f,-.14f+.011f*i), .029f,.01f, Skin);
                // Overlapping, uneven strips at the hem and shoulder.
                trunk.Shaft(new(.081f*s,.15f,.04f),new((.065f+.047f*i)*s,-.28f+.055f*i,.13f-.065f*i),.089f,.003f, i%2 == 0 ? Cloth : Fold);
                trunk.Shaft(new(.211f*s,.634f,.076f),new((.24f+i*.061f)*s,.85f-i*.062f,.18f),.074f,.002f, Cloth);
            }
        }
        torso = trunk.Attach(Body, "Mantle", finish);
        head = MakeHead();
        jaw = MakeJaw();
        for (int i = 0; i < 2; i++) MakeLimbs(i, i == 0 ? -1 : 1);
        Pose(0, 0);
    }

    private Node3D MakeHead()
    {
        var skull = new Shape();
        skull.Oval(new(0,.023f,.026f),new(.196f,.211f,.188f),Cloth);
        skull.Oval(new(0,-.102f,-.033f),new(.141f,.153f,.094f),Hollow);
        skull.Oval(new(0,.062f,-.047f),new(.162f,.135f,.119f),Mask, 14);
        // The narrow bridge runs down between two recessed, angled sockets.
        skull.Shaft(new(0,.1f,-.149f),new(0,-.057f,-.177f),.029f,.012f,Mask);
        for (int s = -1; s <= 1; s += 2)
        {
            skull.Shaft(new(s*.155f,.11f,.006f),new(s*.254f,.27f,.14f),.047f,.011f,Fold);
            skull.Shaft(new(s*.254f,.27f,.14f),new(s*.223f,.343f,.176f),.012f,0,Edge);
            skull.Shaft(new(s*.16f,.048f,0),new(s*.207f,-.31f,.014f),.052f,.003f,Fold);
            skull.Shaft(new(s*.128f,.094f,-.097f),new(s*.098f,-.085f,-.128f),.044f,.011f,Edge);
            skull.Shaft(new(s*.130f,-.01f,-.105f),new(s*.041f,-.063f,-.149f),.035f,.022f,Mask);
            skull.Oval(new(s*.069f,.024f,-.136f),new(.059f,.048f,.035f),Hollow);
            skull.Shaft(new(s*.017f,.052f,-.166f),new(s*.13f,.09f,-.11f),.016f,.021f,Mask);
            skull.Oval(new(s*.063f,.025f,-.17f),new(.021f,.022f,.009f),Iris);
            skull.Oval(new(s*.063f,.025f,-.177f),new(.013f,.016f,.005f),Spark);
            skull.Oval(new(s*.063f,.025f,-.182f),new(.0036f,.011f,.0018f),Hollow, 6);
            skull.Shaft(new(s*.013f,-.032f,-.159f),new(s*.022f,-.054f,-.159f),.003f,.008f,Hollow);
            skull.Shaft(new(s*.014f,-.061f,-.156f),new(s*.083f,-.069f,-.132f),.021f,.016f,Edge);
            for (int i = 0; i < 5; i++)
            {
                float x = (.009f+i*.018f)*s, z = -.158f+i*.005f;
                float length = i == 3 ? .059f : .027f+(i%2)*.01f;
                skull.Shaft(new(x,-.069f,z),new(.93f*x,-.069f-length,z-.004f),.010f,0,Ivory,5);
            }
        }
        // A dark hairline fracture runs across the porcelain above the left eye.
        skull.Shaft(new(-.062f,.157f,-.114f),new(-.028f,.118f,-.15f),.002f,.004f,Hollow,4);
        skull.Shaft(new(-.028f,.118f,-.15f),new(-.049f,.091f,-.16f),.004f,.002f,Hollow,4);
        skull.Shaft(new(-.049f,.091f,-.16f),new(-.037f,.06f,-.165f),.002f,.003f,Hollow,4);
        return skull.Attach(Body, "PorcelainMask", finish);
    }

    private Node3D MakeJaw()
    {
        var mandible = new Shape();
        mandible.Oval(new(0,-.079f,-.087f),new(.092f,.041f,.059f),Edge);
        for (int s = -1; s <= 1; s += 2)
        {
            mandible.Shaft(new(s*.116f,0,0),new(s*.064f,-.076f,-.107f),.025f,.019f,Mask);
            for (int i = 0; i < 4; i++)
            {
                float x = (.015f+.019f*i)*s, z = -.127f+i*.006f;
                mandible.Shaft(new(x,-.073f,z),new(.95f*x,i == 3 ? -.01f : -.032f,z-.008f),.01f,0,Ivory,5);
            }
        }
        return mandible.Attach(head, "Jaw", finish);
    }

    private void MakeLimbs(int i, int s)
    {
        Node3D Limb(string name, float start, float end, Color tint)
        {
            var part = new Shape();
            part.Oval(Vector3.Zero, new(start,start,start),tint);
            part.Shaft(Vector3.Zero,Vector3.Down,start,end,tint,8);
            return part.Attach(Body, name + i, finish);
        }
        thigh[i] = Limb("Thigh",.091f,.055f,Cloth);
        shin[i] = Limb("Shin",.061f,.031f,Fold);
        upper[i] = Limb("Shoulder",.087f,.044f,Cloth);
        forearm[i] = Limb("Forearm",.062f,.031f,Skin);
        var heel = new Shape();
        heel.Oval(new(0,-.022f,-.04f),new(.062f,.055f,.126f),Cloth);
        var palm = new Shape();
        palm.Oval(new(0,-.065f,0),new(.068f,.097f,.04f),Skin);
        palm.Shaft(new(-s*.04f,-.046f,0),new(-s*.111f,-.131f,-.04f),.024f,.008f,Edge);
        var talons = new Shape();
        for (int k = -1; k <= 1; k++)
        {
            float x = k*.042f;
            heel.Shaft(new(x,-.032f,-.08f),new(1.45f*x,-.06f,-.232f),.026f,.001f,Edge);
            var knuckle = new Vector3(x*1.68f,-.104f+.016f*k*k,-.03f);
            talons.Shaft(new(x,0,0),knuckle,.018f,.014f,Skin);
            talons.Shaft(knuckle,knuckle+new Vector3(-x*.5f,-.069f,-.05f),.015f,0,Ivory,5);
        }
        foot[i] = heel.Attach(Body,"Heel"+i,finish);
        hand[i] = palm.Attach(Body,"Hand"+i,finish);
        claws[i] = talons.Attach(hand[i],"Talons",finish);
        claws[i].Position = new(0,-.116f,0);
    }

    public void Pose(float seconds, float lunge)
    {
        float reach = Mathf.SmoothStep(0, 1, lunge);
        float phase = seconds*6.9f, sway = Mathf.Cos(phase)*.042f*(1-reach);
        float height = 1.03f - .037f*Mathf.Abs(Mathf.Sin(phase)) - .109f*reach;
        torso.Position = new(sway,height,-.136f*reach);
        torso.Rotation = new(-.055f-.181f*reach, .15f*Mathf.Sin(phase)*(1-reach), -.86f*sway);
        float twitch = Mathf.Pow(Mathf.Max(0,Mathf.Cos(seconds*4.1f)), 12);
        head.Position = new(sway*.6f,height+.785f-.072f*reach,-.219f-.237f*reach);
        head.Rotation = new(-.086f+.049f*reach, .09f*Mathf.Sin(phase-.3f)*(1-reach),
            (.077f+.093f*Mathf.Sin(seconds*2.3f)-.242f*twitch)*(1-reach)-.048f*reach);
        jaw.Position = new(0,-.057f,-.012f);
        jaw.Rotation = new(-.083f-.055f*Mathf.Sin(seconds*9)-.82f*reach,0,.032f*twitch);
        for (int i = 0; i < 2; i++)
        {
            int s = i*2-1;
            float step = s*Mathf.Sin(phase)*(1-reach), lift = Mathf.Max(0,s*Mathf.Cos(phase))*(1-reach);
            Vector3 hip = torso.Position + new Vector3(s*.101f,.008f,.045f);
            Vector3 ankle = new(s*.14f,.075f+.119f*lift,.33f*step+.22f*reach*s);
            // Bend each knee toward the lens, leaving the planted foot level.
            float bend = Mathf.Sqrt(Mathf.Max(.004f, .525f*.525f-.25f*hip.DistanceSquaredTo(ankle)));
            Vector3 knee = hip.Lerp(ankle,.5f) + new Vector3(s*.032f,0,-bend);
            Span(thigh[i],hip,knee);
            Span(shin[i],knee,ankle);
            foot[i].Position = ankle;
            foot[i].Rotation = new(-.24f*lift,-.16f*s,0);

            Vector3 shoulder = torso.Transform * new Vector3(s*.296f,.598f,.02f);
            Vector3 elbow = shoulder + new Vector3(s*.135f,-.449f,.11f-.16f*step);
            elbow = elbow.Lerp(new Vector3(s*.514f,1.44f,-.385f),reach);
            Vector3 wrist = elbow + new Vector3(s*-.051f,-.513f,-.149f-.18f*step);
            wrist = wrist.Lerp(new Vector3(s*.288f,1.57f,-.661f),reach);
            Span(upper[i],shoulder,elbow);
            Span(forearm[i],elbow,wrist);
            hand[i].Position = wrist;
            hand[i].Rotation = new(.27f+.12f*step+.79f*reach,.42f*s,-s*(.17f+.59f*reach));
            claws[i].Rotation = new(.18f+.18f*Mathf.Sin(phase+s)+.46f*reach,0,0);
        }
    }

    private static void Span(Node3D node, Vector3 start, Vector3 end)
    {
        Vector3 y = start-end;
        Vector3 z = Vector3.Right.Cross(y).Normalized();
        node.Transform = new Transform3D(new Basis(y.Normalized().Cross(z),y,z),start);
    }

    private sealed class Shape
    {
        private readonly List<Vector3> vertices = new(), normals = new();
        private readonly List<Color> colors = new();

        private void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            var normal = (b-a).Cross(c-a);
            if (normal.LengthSquared() < 1e-16f) return;
            normal = normal.Normalized();
            vertices.Add(a); vertices.Add(c); vertices.Add(b); // Godot uses clockwise winding.
            for (int i = 0; i < 3; i++) { normals.Add(normal); colors.Add(color); }
        }

        private void Band(Vector3 a, Vector3 b, Vector3 x, Vector3 z, float r, float t, Color color, int sides)
        {
            Vector3 p = a + x*r, q = b + x*t;
            for (int i = 1; i <= sides; i++)
            {
                float angle = Mathf.Tau*i/sides;
                Vector3 d = x*Mathf.Cos(angle) + z*Mathf.Sin(angle);
                Vector3 u = a+d*r, v = b+d*t;
                Triangle(p,q,v,color); Triangle(p,v,u,color);
                p = u; q = v;
            }
        }

        public void Shaft(Vector3 a, Vector3 b, float r, float t, Color color, int sides = 7)
        {
            Vector3 y = (b-a).Normalized();
            Vector3 x = y.Cross(Mathf.Abs(y.Z) > .88f ? Vector3.Up : Vector3.Back).Normalized();
            Band(a,b,x,x.Cross(y),r,t,color,sides);
        }

        public void Oval(Vector3 center, Vector3 radius, Color color, int sides = 10)
        {
            int rings = sides / 2 + 1;
            Vector3 a = center-Vector3.Up*radius.Y;
            float r = 0;
            for (int i = 1; i <= rings; i++)
            {
                float angle = Mathf.Pi*i/rings;
                Vector3 b = center-Vector3.Up*(radius.Y*Mathf.Cos(angle));
                float t = i == rings ? 0 : Mathf.Sin(angle);
                Band(a,b,Vector3.Right*radius.X,Vector3.Back*radius.Z,r,t,color,sides);
                a = b; r = t;
            }
        }

        public Node3D Attach(Node3D parent, string name, Material material)
        {
            var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = colors.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            var part = new MeshInstance3D { Name = name, Mesh = mesh, MaterialOverride = material,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            parent.AddChild(part);
            return part;
        }
    }
}
