using System.Collections.Generic;
using Godot;

namespace Recovered_d;

// The Bellkeeper. Each rigid part is a single batch, including its differently
// coloured facets. All dimensions are in metres, with the floor at local Y=0.
internal sealed partial class SosyVisitor
{
    private readonly Node3D torso, head, jaw;
    private readonly Node3D[] thigh = new Node3D[2], shin = new Node3D[2], foot = new Node3D[2],
        upper = new Node3D[2], forearm = new Node3D[2], hand = new Node3D[2], claws = new Node3D[2];

    public Node3D Body { get; } = new() { Name = "Bellkeeper" };
    public Vector3 Face => head.ToGlobal(new Vector3(0, -.035f, -.155f));

    public SosyVisitor(Node3D parent)
    {
        parent.AddChild(Body);
        torso = MakeTorso();
        head = MakeHead();
        jaw = MakeJaw();
        for (int i = 0; i < 2; i++) MakeLimbs(i, i == 0 ? -1 : 1);
        Pose(0, 0);
    }

    public const float Stride = .64f;

    // Sample the path at the last and next heel strikes. During stance the
    // contact stays fixed on the floor, even as the pelvis turns the corner.
    private static Vector3 Footfall(Curve3D path, float distance, int side)
    {
        var along = path.SampleBaked(distance + .08f) - path.SampleBaked(distance - .08f);
        return path.SampleBaked(distance) + along.Normalized().Cross(Vector3.Up) * (.116f * side);
    }

    public void Pose(float seconds, float lunge) => Pose(seconds, lunge, null, seconds*1.4f,0,0);

    public void Pose(float seconds, float lunge, Curve3D path, float distance, float gather, float glance)
    {
        float reach = Mathf.SmoothStep(0, 1, lunge);
        float phase = distance / Stride * Mathf.Pi;
        float breathing = Mathf.Sin(4.1f*seconds + .12f*Mathf.Sin(seconds*8.4f));
        float sway = (.039f*Mathf.Sin(phase)+.008f*breathing)*(1-reach);
        float height = .993f - .024f*Mathf.Cos(2*phase) - .156f*gather - .076f*reach;
        torso.Position = new(sway,height,-.154f*reach);
        torso.Rotation = new(-.118f-.143f*gather-.155f*reach+.017f*breathing,
            .155f*Mathf.Cos(phase-.3f)*(1-reach), -.81f*sway);
        float twitch = Mathf.SmoothStep(.76f,.94f,seconds) - Mathf.SmoothStep(1.31f,1.69f,seconds);
        head.Position = new(sway*.67f,height+.734f+.013f*breathing-.078f*reach,-.25f-.09f*gather-.219f*reach);
        head.Rotation = new(-.074f+.1f*gather+.041f*reach+.019f*Mathf.Cos(phase),
            (glance+.048f*Mathf.Sin(phase-.22f))*(1-reach),
            (.045f+.049f*Mathf.Sin(seconds*2.3f)-.215f*twitch-.13f*gather)*(1-reach)-.062f*reach);
        jaw.Position = new(0,-.057f-.016f*reach,-.012f-.073f*reach);
        jaw.Rotation = new(-.054f-.033f*breathing-.136f*gather-.56f*reach,0,.03f*twitch);
        for (int i = 0; i < 2; i++)
        {
            int s = i*2-1;
            float gait = distance / Stride + i;
            float cycle = Mathf.PosMod(gait,2f);
            float swing = Mathf.SmoothStep(1.02f,1.99f,cycle);
            float lift = Mathf.Sin(swing*Mathf.Pi)*(1-reach);
            float step = s*Mathf.Cos(phase-.28f)*(1-reach);
            Vector3 hip = torso.Position + new Vector3(s*.101f,.008f,.045f);
            Vector3 ankle = new(s*.14f,0,.31f*step);
            if (path != null)
            {
                float last = distance + (.5f-cycle)*Stride;
                var planted = Footfall(path,last,s).Lerp(Footfall(path,last+2*Stride,s),swing);
                ankle = Body.Basis.Inverse() * (planted - Body.Position);
            }
            ankle = ankle.Lerp(new(s*.178f,0,.26f*s+.085f),reach);
            ankle.Y = .08f+.122f*lift;
            var axis = (ankle-hip).Normalized();
            var pole = new Vector3(s*.15f,0,-1);
            float bend = Mathf.Sqrt(Mathf.Max(.005f,.525f*.525f-.25f*hip.DistanceSquaredTo(ankle)));
            Vector3 knee = hip.Lerp(ankle,.5f) + (pole-axis*axis.Dot(pole)).Normalized()*bend;
            Span(thigh[i],hip,knee);
            Span(shin[i],knee,ankle);
            foot[i].Position = ankle;
            foot[i].Rotation = new(-.32f*lift,-.16f*s,0);

            Vector3 shoulder = torso.Transform * new Vector3(s*.296f,.598f,.02f);
            Vector3 elbow = shoulder + new Vector3(s*.135f,-.449f,.11f-.16f*step);
            float grab = Mathf.SmoothStep(0,1,Mathf.Clamp(lunge * 1.17f - i*.16f,0,1));
            elbow += new Vector3(s*.14f, .144f, .12f) * gather;
            elbow = elbow.Lerp(new Vector3(s*.514f,1.44f-.042f*s,-.385f),grab);
            Vector3 wrist = elbow + new Vector3(s*-.051f,-.513f,-.149f-.18f*step);
            wrist += new Vector3(.05f*s,.16f,-.16f)*gather;
            wrist = wrist.Lerp(new Vector3(s*.288f,1.57f-.058f*s,-.661f),grab);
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

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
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
