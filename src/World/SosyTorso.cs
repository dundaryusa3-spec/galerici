using Godot;

namespace Recovered_d;

internal sealed partial class SosyVisitor
{
    // Garment fibres, dirt and broken blood vessels are anchored to each animated limb.
    private const string BodySurface = """
        shader_type spatial;
        render_mode cull_disabled, specular_disabled;
        varying vec3 p;
        void vertex(){ p=VERTEX; }
        float speck(vec2 st){
            vec3 q=fract(st.xyx*vec3(.1031,.1030,.0973));
            q+=dot(q,q.yzx+33.33);
            return fract((q.x+q.y)*q.z);
        }
        float fleck(vec2 uv){
            vec2 i=floor(uv),f=fract(uv);
            f=f*f*(3.-2.*f);
            return mix(mix(speck(i),speck(i+vec2(1,0)),f.x),
                       mix(speck(i+vec2(0,1)),speck(i+vec2(1)),f.x),f.y);
        }
        void fragment(){
            vec2 uv=p.xy+vec2(.63,.19)*p.z;
            float fine=fleck(uv*270.), scuff=fleck(uv*49.+.13*fine);
            float patches=fleck(uv*12.+scuff*.32);
            vec3 dye=COLOR.rgb;
            if(COLOR.a>.85){
                float fissure=abs(fleck(uv*54.+.31*scuff)-.48);
                dye=mix(dye,vec3(.28,.048,.038),.39*(1.-smoothstep(.007,.055,fissure)));
                dye=mix(dye,vec3(.34,.075,.045),smoothstep(.61,.82,patches+.12*scuff));
            } else if(COLOR.a>.55){
                float stain=patches+.19*scuff+.18*fine+.10*sin(uv.x*99.);
                dye=mix(dye,dye*vec3(.49,.39,.28),smoothstep(.54,.81,stain));
                dye=mix(dye,vec3(.245,.074,.051),smoothstep(.94,1.15,stain));
                dye*=.94+.06*sin(uv.x*740.+sin(uv.y*72.));
            }
            vec3 n=normalize(NORMAL);
            float key=max(0.,dot(n,normalize(vec3(-.46,.78,.43))));
            float rim=pow(1.-clamp(dot(n,VIEW),0.,1.),2.5);
            vec3 shade=dye*(.39+.68*key)*(.66+.31*fine+.29*scuff)+vec3(.076,.096,.107)*rim;
            ALBEDO=dye*.16;
            ROUGHNESS=.94;
            EMISSION=OUTPUT_IS_SRGB ? shade : pow(shade,vec3(2.2));
        }
        """;

    private readonly ShaderMaterial bodyFinish = new() { Shader = new Shader { Code = BodySurface } };
    private static readonly Color HideTone = new("B08673"), BruiseTone = new("835145"),
        SinewTone = new("D0A687"), SoreTone = new("6A231E",.34f), ScabTone = new("311715",.34f),
        TankTone = new("9C9B90",.71f), RagTone = new("747365",.71f), SeamTone = new("B8B5A2",.71f),
        DenimTone = new("39454E",.72f), FrayTone = new("707775",.71f), BootTone = new("352824",.34f);

    // Horizontal sections run from pelvis to neck. -Z is forward.
    private static Vector3 ChestPoint(float a, float y, float drape)
    {
        float x = Mathf.Sin(a), z = Mathf.Cos(a);
        float chest = Mathf.Exp(-Mathf.Pow((y-.537f)*4.9f,2));
        float hip = Mathf.Exp(-Mathf.Pow((y-.012f)*7.6f,2));
        float w = .136f+.114f*chest+.049f*hip+.043f*Mathf.SmoothStep(.52f,.64f,y);
        float depth = .105f+.049f*chest+.017f*hip;
        float rib = .009f*Mathf.Sin(119*y-5*Mathf.Abs(x))*Mathf.SmoothStep(.2f,.32f,y)
            *(1-Mathf.SmoothStep(.43f,.54f,y))*Mathf.Max(z,0);
        float cloth = drape*(.019f+.006f*Mathf.Sin(a*17+4*y)+.003f*Mathf.Sin(53*y+8*a));
        return new(x*(w+cloth), y, .038f-.098f*y*y-z*(depth+rib+cloth));
    }

    private static void TorsoSurface(Shape part, bool shirt)
    {
        const int cuts = 64, rows = 34;
        Vector3 Point(int col, int row)
        {
            float a = (col-cuts/2)*Mathf.Tau/cuts;
            float t = row/(float)rows;
            float s = Mathf.Abs(Mathf.Sin(a));
            if (!shirt) return ChestPoint(a, -.05f+.69f*t, 0);
            float top = (.494f+.061f*Mathf.Sin(a)+.073f*Mathf.Max(0,-Mathf.Cos(a)));
            float strap = Mathf.SmoothStep(.33f,.59f,s)*(1-Mathf.SmoothStep(.74f,.96f,s));
            top = Mathf.Lerp(top,.665f,strap)-.087f*Mathf.SmoothStep(.78f,1,s);
            float hem = .052f+.033f*Mathf.Sin(a*4)+.021f*Mathf.Cos(a*13)+.025f*Mathf.Sin(a*27);
            float y = Mathf.Lerp(hem,top,t);
            return ChestPoint(a,y,1);
        }
        for(int col=0; col<cuts; col++)
        for(int k=0; k<rows; k++)
        {
            var a=Point(col,k); var b=Point(col,k+1);
            var c=Point(col+1,k+1); var d=Point(col+1,k);
            float x = a.X, y = a.Y;
            float tear = .008f*Mathf.Sin(k*37+col*53);
            if(shirt && a.Z<0 && (
                Mathf.Abs(x+.115f-.45f*(y-.375f)) < .067f+tear && Mathf.Abs(y-.38f+.3f*x)<.081f+tear ||
                Mathf.Abs(x-.082f) < .043f+tear && Mathf.Abs(y-.205f-.42f*x)<.046f+tear ||
                Mathf.Abs(x+.043f)<.024f+tear && y<.165f+tear ||
                Mathf.Abs(x-.153f)<.018f+tear && Mathf.Abs(y-.437f)<.026f+tear)) continue;
            var color = shirt ? (k==rows-1 ? SeamTone : k<2 ? RagTone : TankTone) :
                (Mathf.Abs(x+.099f)<.067f && y>.285f && y<.52f ? BruiseTone : HideTone);
            part.Triangle(a,b,c,color); part.Triangle(a,c,d,color);
        }
    }

    // Each bracket grows outward from a narrow base into a fluted, scalloped shelf.
    private static void Bracket(Shape part, Vector3 basePoint, int side, float scale, float pitch)
    {
        Vector3 Leaf(int index, float radius)
        {
            float a = (index-10)*.122f;
            float rim = radius*(1+.072f*Mathf.Sin(12*a+pitch*6)+.045f*Mathf.Cos(19*a));
            return basePoint+scale*new Vector3(side*rim*Mathf.Cos(a),
                radius*(pitch+.084f*Mathf.Cos(index*2.8f)+.14f*rim),rim*Mathf.Sin(a)-.29f*radius);
        }
        Color gill = new("A44A21",.34f), edge = new("E5B872",.34f), body = new("C77C32",.34f);
        for(int i=0;i<20;i++)
        {
            var a=Leaf(i,.74f); var b=Leaf(i+1,.74f);
            var c=Leaf(i,1); var d=Leaf(i+1,1);
            part.Triangle(basePoint,a,b,i%2==0?gill:body);
            part.Triangle(a,c,d,body); part.Triangle(a,d,b,i%3==0?edge:body);
            part.Shaft(c,d,.003f,.003f,edge,4);
        }
    }

    private Node3D MakeTorso()
    {
        var p = new Shape();
        TorsoSurface(p,false);
        TorsoSurface(p,true);
        p.Oval(new(0,.005f,.038f),new(.202f,.132f,.139f),DenimTone,16);
        p.Oval(new(0,.61f,-.016f),new(.29f,.082f,.141f),HideTone,16);
        p.Shaft(new(0,.575f,-.019f),new(0,.738f,-.171f),.132f,.096f,BruiseTone,16);
        for(int s=-1;s<=1;s+=2)
        {
            p.Shaft(new(.071f*s,.681f,-.159f),new(.166f*s,.572f,-.119f),.028f,.006f,SinewTone);
            p.Shaft(new(.035f*s,.566f,-.17f),new(.214f*s,.614f,-.035f),.015f,.018f,HideTone);
            for(int k=0;k<5;k++)
            {
                float y=.306f+k*.046f;
                p.Shaft(ChestPoint(s*.25f,y+.013f,0),ChestPoint(s*.71f,y-.017f,0),.01f,.012f,SinewTone);
            }
            for(int j=0;j<6;j++)
            {
                float u=s*(.138f+.011f*j);
                p.Shaft(new(u,.634f,-.147f),new(u,.699f,-.018f),.01f,.012f,TankTone);
                p.Shaft(new(u,.699f,-.018f),new(u,.631f,.111f),.012f,.009f,RagTone);
            }
            for(int k=0;k<7;k++)
            {
                float x = s*(.045f+.017f*k);
                p.Shaft(new(x,.107f,-.096f),new(x+.01f,.006f+.037f*Mathf.Sin(5*k),-.108f),.009f,.001f,RagTone,4);
            }
        }
        for(int k=0;k<8;k++)
            Bracket(p,new(-.104f-.022f*k,.668f-.011f*k,-.106f+.026f*k),-1,
                .089f+.039f*Mathf.Sin(1.5f*k),.5f+.28f*Mathf.Sin(k));
        for(int k=0;k<3;k++) Bracket(p,new(.095f,.658f,-.092f+.041f*k),1,.065f,.49f+k*.21f);
        return p.Attach(Body,"TornTank",bodyFinish);
    }

    // Pose.Span scales the local Y axis to the bone's actual length.
    private void MakeLimbs(int i, int s)
    {
        var leg = new Shape();
        leg.Oval(new(0,-.14f,0),new(.102f,.323f,.12f),DenimTone,12);
        leg.Shaft(new(0,-.14f,0),new(0,-.97f,0),.109f,.068f,DenimTone,12);
        leg.Shaft(new(s*.101f,-.092f,0),new(s*.071f,-.96f,0),.005f,.004f,FrayTone,5);
        for(int k=0;k<5;k++)
        {
            float y = -.27f-k*.132f;
            float r=.101f-k*.007f;
            leg.Shaft(new(-r*.66f,y,-r*.65f),new(.018f,y-.076f,-r*.92f),.012f,.003f,
                k%2==0 ? FrayTone : DenimTone);
        }
        thigh[i]=leg.Attach(Body,"Thigh"+i,bodyFinish);
        var calf=new Shape();
        calf.Oval(Vector3.Zero,new(.071f,.15f,.083f),DenimTone);
        if(s<0)
        {
            calf.Oval(new(0,.012f,-.064f),new(.051f,.112f,.032f),BruiseTone);
            for(int j=0;j<4;j++)
                calf.Shaft(new(-.058f,.078f-j*.057f,-.06f),new(.046f,.104f-j*.057f,-.076f),.005f,.002f,FrayTone,4);
        }
        calf.Shaft(Vector3.Zero,Vector3.Down,.068f,.048f,DenimTone,12);
        calf.Oval(new(0,-.32f,.025f),new(.072f,.32f,.074f),DenimTone);
        for(int k=0;k<4;k++)
            calf.Oval(new(0,-.79f-k*.054f,.008f),new(.061f,.041f,.068f),k==3 ? FrayTone : DenimTone);
        shin[i]=calf.Attach(Body,"Shin"+i,bodyFinish);
        var shoe=new Shape();
        shoe.Oval(new(0,.006f,.002f),new(.065f,.079f,.077f),BootTone);
        shoe.Oval(new(0,-.017f,-.076f),new(.072f,.057f,.152f),BootTone,12);
        shoe.Oval(new(0,-.053f,-.073f),new(.078f,.029f,.16f),ScabTone,12);
        foot[i]=shoe.Attach(Body,"Heel"+i,bodyFinish);

        var arm=new Shape();
        arm.Oval(new(0,-.064f,0),new(.091f,.235f,.1f),HideTone,12);
        arm.Shaft(Vector3.Zero,Vector3.Down,.072f,.043f,BruiseTone,10);
        arm.Oval(new(0,-.422f,-.018f),new(.068f,.373f,.063f),HideTone,12);
        arm.Oval(new(s*.013f,-.38f,.029f),new(.062f,.384f,.051f),BruiseTone);
        if(s<0)
            for(int k=0;k<5;k++) Bracket(arm,new(-.047f,-.02f-.076f*k,.024f*k-.052f),s,.086f-.008f*k,.85f);
        upper[i]=arm.Attach(Body,"Shoulder"+i,bodyFinish);

        var elbow=new Shape();
        elbow.Oval(Vector3.Zero,new(.05f,.118f,.059f),BruiseTone);
        elbow.Shaft(Vector3.Zero,Vector3.Down,.056f,.032f,HideTone,10);
        elbow.Oval(new(s*.016f,-.259f,-.008f),new(.054f,.294f,.065f),HideTone,12);
        for(int k=-1;k<=1;k++)
            elbow.Shaft(new(k*.027f,-.27f,-.055f),new(k*.015f,-.98f,-.027f),.01f,.003f,BruiseTone,5);
        for(int k=0;k<12;k++)
        {
            float x=.019f*Mathf.Sin(k*3.3f);
            float y=-.193f-.053f*k+.062f*s;
            var spot=new Vector3(x,y,k<5 ? -.064f : -.044f);
            elbow.Oval(spot,new(.015f,.042f,.011f),SoreTone,6);
            elbow.Oval(spot+new Vector3(.002f,-.005f,-.008f),new(.008f,.023f,.006f),ScabTone,6);
        }
        forearm[i]=elbow.Attach(Body,"Forearm"+i,bodyFinish);

        var palm=new Shape();
        palm.Oval(new(0,-.057f,0),new(.06f,.081f,.037f),BruiseTone,12);
        palm.Shaft(new(-s*.031f,-.025f,0),new(-s*.079f,-.09f,-.013f),.021f,.015f,BruiseTone);
        palm.Shaft(new(-s*.079f,-.09f,-.013f),new(-s*.092f,-.134f,-.044f),.015f,.004f,ScabTone);
        var digits=new Shape();
        for(int j=0;j<4;j++)
        {
            float x=s*(j-1.5f)*.028f;
            float length=.151f-.015f*Mathf.Abs(j-1)-.009f*(j==3?1:0);
            var start=new Vector3(x,0,0);
            var joint=new Vector3(1.36f*x,-length*.49f,-.008f);
            var tip=new Vector3(1.56f*x,-length*.85f,-.03f);
            var nail=new Vector3(1.44f*x,-length,-.058f);
            palm.Shaft(new(x*.48f,-.018f,-.021f),new(x,-.107f,-.024f),.004f,.007f,SinewTone,5);
            digits.Oval(start,new(.017f,.02f,.019f),SoreTone,8);
            digits.Shaft(start,joint,.016f,.012f,BruiseTone);
            digits.Oval(joint,new(.014f,.015f,.015f),SoreTone,8);
            digits.Shaft(joint,tip,.013f,.011f,SoreTone);
            digits.Shaft(tip,nail,.012f,.006f,ScabTone);
            digits.Shaft(nail,nail+new Vector3(-x*.2f,.004f,-.018f),.0065f,0,ScabTone,5);
        }
        hand[i]=palm.Attach(Body,"Hand"+i,bodyFinish);
        claws[i]=digits.Attach(hand[i],"Fingers",bodyFinish);
        claws[i].Position=new(0,-.108f,0);
    }
}
