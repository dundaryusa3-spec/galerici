using Godot;

namespace Recovered_d;

internal sealed partial class SosyVisitor
{
    // Mottling and dried blood follow the local surface through every head turn.
    private const string FaceShader = """
        shader_type spatial;
        render_mode specular_disabled, cull_disabled;
        varying vec3 skin;
        void vertex(){ skin = VERTEX; }
        float hash(vec2 p) {
            vec3 q = fract(p.xyx * vec3(.1031,.1030,.0973));
            q += dot(q,q.yzx+33.33);
            return fract((q.x+q.y)*q.z);
        }
        float grain(vec2 p) {
            vec2 i = floor(p), f=fract(p);
            f=f*f*(3.0-2.0*f);
            return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),
                       mix(hash(i+vec2(0,1)),hash(i+vec2(1)),f.x),f.y);
        }
        void fragment(){
            vec3 n = normalize(NORMAL);
            vec2 uv=skin.xy+vec2(.19,.11)*skin.z;
            float rough = grain(uv*130.0);
            float pit = grain(uv*480.0);
            float relief = grain(uv*34.0);
            vec3 tint = COLOR.rgb;
            float light = max(0.,dot(n,normalize(vec3(-.47,.81,.34))));
            float rim = pow(1.-clamp(dot(n,VIEW),0.,1.),2.2);
            vec3 base = tint*(.47+.58*light)*(.69+.31*rough+.26*pit+.19*relief);
            if(COLOR.a > .94){
                // Patchy capillaries and gouges, brightest across the cheekbones.
                float vein = abs(grain(uv*47.+.13*rough)-.48);
                base *= 1.-.35*(1.-smoothstep(0.,.048,vein))*(1.-relief);
                base += vec3(.055,.085,.125)*rim*min(1.,tint.g*2.);
                float x = skin.x + .005*(rough-.5)+.003*pit;
                float tear = min(abs(x-.069+skin.y*.075),abs(x+.055-skin.y*.137));
                float cut = abs(x+.09-skin.y*.38+.01*relief);
                float wound = min(tear+.005*smoothstep(-.105,-.03,-skin.y),cut+.005*step(skin.y,.021));
                if (skin.z < -.065 && (skin.y<.009 || cut<.012)) {
                    float opacity = 1.-smoothstep(.001,.008+rough*.006,wound);
                    base=mix(base,vec3(.36,.027,.035)*(.38+light+.4*pit),opacity);
                }
            }
            if(COLOR.a > .25 && COLOR.a < .45) {
                float mottling = .79+.27*rough+.19*pit+.16*relief;
                base = tint*(.61+.35*light)*mottling;
            }
            ALBEDO = tint*.14;
            EMISSION = OUTPUT_IS_SRGB ? base : pow(max(base,vec3(0.)),vec3(2.2));
            ROUGHNESS=.87;
        }
        """;

    private readonly ShaderMaterial flesh = new() { Shader = new Shader { Code = FaceShader } };
    private static readonly Color VoidTone = new("07050A", .23f), Gum = new("771D29",.6f),
        Rot = new("411722",.65f), Bone = new("CBBC98",.67f), Lip = new("975557",.7f);

    private static float Bell(float d) => Mathf.Exp(-d*d);

    // A continuous, indexed head surface, sculpted in horizontal cross sections.
    // The front is sampled more densely than the unlit back of the skull.
    private static Vector3 Sculpt(float angle, float y, out Color color)
    {
        float side = Mathf.Sin(angle), front = Mathf.Cos(angle);
        float cap = Mathf.Sqrt(Mathf.Max(.00001f,1-Mathf.Pow(y/.219f, 2)));
        float width = (.159f-.029f*Bell((y+.10f)/.066f)+.007f*Bell(y/.035f))*cap;
        float x = side*width+.005f*Mathf.Sin(y*19);
        float a = Mathf.Abs(x);
        float skew = y-.068f*x;
        float cheek = Bell((a-.103f)/.044f)*Bell((skew+.023f-.37f*(a-.095f))/.024f);
        float fold = Bell((a-.033f+.69f*(skew+.034f))/.009f)*Bell((skew+.056f)/.027f);
        float lipY = skew+.078f-.028f*Mathf.Pow(a/.092f,2)+.003f*Mathf.Sin(221*x);
        float lip = Bell(lipY/.014f)*Bell(Mathf.Pow(a/.101f,4));
        float mouth = (1-Mathf.SmoothStep(-.012f,.003f,lipY))
            *(1-Mathf.SmoothStep(.094f,.116f,a));
        float tear = Bell((x+.088f-skew*.38f+.002f*Mathf.Sin(331*y))/.005f)*Bell((y-.082f)/.07f);
        float depth = .161f*cap*front;
        float details = .026f*cheek-.013f*fold+.012f*lip-.068f*mouth-.009f*tear;
        float z = -depth-details*Mathf.SmoothStep(0,.54f,front);
        z+=.0017f*Mathf.Sin(103*x+17*y)*Mathf.Sin(81*y);
        float fade = Mathf.SmoothStep(.05f,.84f,front);
        color = new Color("262331").Lerp(new Color("A05243"),fade);
        color = color.Lerp(new Color("523D46"),.42f*fold+.28f*(1-fade));
        color = color.Lerp(new Color("07050C"),Mathf.Clamp(mouth*1.36f,0,1));
        color = color.Lerp(new Color("671A20"),Mathf.Clamp(lip*.88f+tear*1.3f,0,1));
        color = color.Lerp(new Color("440F0D"),Mathf.SmoothStep(-.078f,-.023f,y)*fade);
        return new Vector3(x,y,z);
    }

    private Node3D MakeHead()
    {
        const int columns = 112, rows = 80;
        var points = new Vector3[(rows+1)*columns];
        var normals = new Vector3[points.Length];
        var colors = new Color[points.Length];
        var indices = new int[rows*columns*6];
        for(int i=0;i<=rows;i++)
        for(int j=0;j<columns;j++)
        {
            float a = (j*2f/columns-1)*Mathf.Pi;
            int k = i*columns+j;
            points[k] = Sculpt(a-.51f*Mathf.Sin(a), (i*2f/rows-1)*.219f, out colors[k]);
        }
        for(int i=0;i<=rows;i++)
        for(int j=0;j<columns;j++)
        {
            int k=i*columns+j, right=i*columns+(j+1)%columns;
            var tangent=points[right]-points[i*columns+(j+columns-1)%columns];
            var up=points[i==rows?k:k+columns]-points[i==0?k:k-columns];
            normals[k]=up.Cross(tangent).Normalized();
            if(i==rows) continue;
            indices[k*6]=k; indices[k*6+1]=right; indices[k*6+2]=k+columns;
            indices[k*6+3]=right; indices[k*6+4]=right+columns; indices[k*6+5]=k+columns;
        }
        var data = new Godot.Collections.Array();
        data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex] = points;
        data[(int)Mesh.ArrayType.Normal] = normals;
        data[(int)Mesh.ArrayType.Color] = colors;
        data[(int)Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
        var node = new MeshInstance3D {Name="Visage", Mesh=mesh, MaterialOverride=flesh,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        Body.AddChild(node);
        var features = new Shape();
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=0;k<13;k++)
            {
                float r=.006f+.003f*Mathf.Sin(k*137+s);
                Vector3 place=new(s*(.112f+.021f*Mathf.Sin(k*5)),-.127f-.008f*k,-.021f+.037f*Mathf.Sin(k*4));
                features.Oval(place,new(r,r*1.32f,r),k%4==0?Lip:Rot,8);
                features.Oval(place+new Vector3(.003f*s,.003f,-r),new(r*.43f,r*.63f,r*.48f),Bone,6);
            }
            features.Oval(new(s*.1f,-.121f,-.036f),new(.041f,.125f,.084f),new Color("88382F"),14);
            features.Oval(new(s*.115f,-.06f,-.056f),new(.046f,.082f,.081f),new Color("AA6951"),14);
            // Ragged edges at the torn corners of the mouth.
            for (int i=0;i<5;i++)
            {
                float x=.085f+.005f*i;
                features.Shaft(new(x*s,-.046f,-.125f+i*.005f),
                    new((x-.013f)*s,-.107f+.022f*Mathf.Sin(i+s),-.123f+i*.006f),
                    .007f,.0004f, i%2==1 ? Lip : Rot);
            }
        }
        features.Oval(new(0,-.122f,-.062f),new(.088f,.092f,.061f),VoidTone,16);
        Teeth(features,false);
        features.Attach(node,"Tissue",flesh);
        Crown(node);
        return node;
    }

    // Each curled shelf has a separate growth axis and a pleated underside.
    // All shelves share one indexed mesh so the crown adds a single draw call.
    private void Crown(Node3D node)
    {
        const int across=56, rows=14, count=17;
        const int stride=across+1;
        var v=new Vector3[(rows+1)*stride*count];
        var c=new Color[v.Length];
        var n=new Vector3[v.Length];
        var indices=new int[rows*across*6*count];
        int next=0, first=0, seed=0;
        void Shelf(float x,float y,float z,float rotation,float spread,float length,float tilt)
        {
            int id=++seed;
            for(int i=0;i<=rows;i++)
            for(int j=0;j<=across;j++)
            {
                int k=first+i*stride+j;
                float t=(float)i/rows, u=j*2f/across-1;
                float a=rotation+spread*u+.051f*Mathf.Sin(5*t+id);
                float curl=Mathf.SmoothStep(.75f,1,t);
                float lobes=Mathf.Sin(13*u+id)+.56f*Mathf.Sin(27*u-id)+.34f*Mathf.Sin(46*u+id);
                float rib=Mathf.Sin(68*u+id+1.6f*t+.72f*Mathf.Sin(19*u));
                float radius=length*(.045f+t-.073f*curl*curl)*(1-.16f*u*u+.055f*lobes);
                float depth=tilt*t-.033f*Mathf.Sin(3*t)+.015f*curl
                    +t*(.0028f*rib+.014f*Mathf.Sin(7*u+id)+lobes*.006f);
                v[k]=new Vector3(x+radius*Mathf.Sin(a),y+radius*Mathf.Cos(a),z+depth);
                float band=t+.037f*lobes+.025f*rib;
                Color shade=new Color("400C11").Lerp(new Color("A33B17"),Mathf.SmoothStep(.05f,.65f,band));
                shade=shade.Lerp(new Color("D98B38"),Mathf.SmoothStep(.54f,.9f,band));
                shade=shade.Lerp(new Color("FCD58D"),Mathf.SmoothStep(.88f,1,band));
                shade=shade.Lerp(new Color("F4D2AD"),Mathf.SmoothStep(-.12f,1,rib)*.62f*t);
                shade*=.81f+.17f*rib+.08f*Mathf.Sin(t*31+lobes);
                shade.A=.36f;
                c[k]=shade;
            }
            for(int i=0;i<=rows;i++)
            for(int j=0;j<=across;j++)
            {
                int k=first+i*stride+j;
                Vector3 tangent=v[j==across?k:k+1]-v[j==0?k:k-1];
                Vector3 up=v[i==rows?k:k+stride]-v[i==0?k:k-stride];
                n[k]=up.Cross(tangent).Normalized();
                if(i==rows||j==across)continue;
                indices[next++]=k; indices[next++]=k+1; indices[next++]=k+stride;
                indices[next++]=k+1; indices[next++]=k+stride+1; indices[next++]=k+stride;
            }
            first+=stride*(rows+1);
        }
        Shelf(.04f,.036f,-.024f,.34f,.64f,.261f,.071f);
        Shelf(-.03f,.03f,-.042f,-.56f,.66f,.23f,.028f);
        Shelf(.053f,.025f,-.083f,1.18f,.74f,.2f,.062f);
        Shelf(-.051f,.008f,-.089f,-1.15f,.64f,.203f,.052f);
        Shelf(.026f,.014f,-.124f,.19f,.54f,.256f,.052f);
        Shelf(-.029f,.008f,-.126f,-.45f,.67f,.234f,.074f);
        Shelf(.064f,-.033f,-.118f,1.34f,.57f,.191f,.073f);
        Shelf(-.058f,-.041f,-.119f,-1.39f,.63f,.183f,.074f);
        Shelf(.014f,-.006f,-.158f,.80f,.69f,.206f,.027f);
        Shelf(-.01f,-.011f,-.156f,-.71f,.55f,.198f,.041f);
        Shelf(.046f,-.048f,-.15f,1.41f,.6f,.154f,.062f);
        Shelf(-.05f,-.042f,-.154f,-1.32f,.58f,.147f,.064f);
        Shelf(.006f,-.042f,-.169f,.48f,.51f,.15f,.019f);
        Shelf(-.012f,-.049f,-.171f,-.67f,.66f,.126f,.032f);
        Shelf(.027f,-.046f,-.16f,1.22f,.45f,.115f,.033f);
        Shelf(.011f,.018f,-.164f,.07f,.36f,.202f,.007f);
        Shelf(-.005f,-.025f,-.17f,-.22f,.31f,.107f,.012f);
        var arrays=new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex]=v;
        arrays[(int)Mesh.ArrayType.Normal]=n;
        arrays[(int)Mesh.ArrayType.Color]=c;
        arrays[(int)Mesh.ArrayType.Index]=indices;
        var mesh=new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
        node.AddChild(new MeshInstance3D{Name="FrilledGrowth",Mesh=mesh,MaterialOverride=flesh,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
    }

    private static void Teeth(Shape shape, bool lower)
    {
        for (int i=-6;i<=6;i++)
        {
            float x=.0103f*i, offset=Mathf.Sin(7*i+(lower?1:3));
            float y=lower?-.074f+.019f*(i*i/36f):-.071f-.017f*(i*i/36f)+x*.066f;
            Vector3 root=new(x,y+.003f*offset,(lower?-.14f:-.159f)+i*i*.00071f);
            shape.Oval(root,new(.011f,.009f,.011f),i%3==0?Rot:Gum,8);
            if(i==(lower?-3:5)) continue;
            float len=.020f+.004f*offset;
            if(lower)len+=.008f;
            var tip=root+new Vector3(.006f*offset-x*.075f,lower?len:-len,lower?.011f:-.008f);
            var bend=root.Lerp(tip,.62f)+new Vector3(.002f*offset,0,-.005f);
            float thick=.0052f+.0008f*offset;
            shape.Shaft(root,bend,.0078f,thick,i%4==1?Lip:Bone,7);
            shape.Shaft(bend,tip,thick,.0042f,Bone,7);
            shape.Oval(tip,new(.0042f,.0014f,.0037f),Bone,6);
        }
    }

    private Node3D MakeJaw()
    {
        var jawMesh = new Shape();
        jawMesh.Oval(new(0,-.088f,-.084f),new(.094f,.035f,.068f),new Color("983C30"),16);
        jawMesh.Oval(new(0,-.071f,-.096f),new(.070f,.023f,.041f),Rot,14);
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<=9;i++)
            {
                float t=i/9f;
                float x=.061f+.03f*Mathf.Sin(Mathf.Pi*t);
                Vector3 p=new(x*s,.012f-.091f*t,-.01f-.103f*t);
                jawMesh.Oval(p,new(.027f,.031f,.026f),new Color("913D33"),10);
                jawMesh.Oval(p+new Vector3(-s*.017f,.005f,-.016f),new(.012f,.019f,.017f),Gum,8);
            }
        }
        Teeth(jawMesh,true);
        return jawMesh.Attach(head,"Jaw",flesh);
    }
}
