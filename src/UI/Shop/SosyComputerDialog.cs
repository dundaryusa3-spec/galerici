using Godot;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_m;
using Recovered_D;
using Recovered_C;
namespace Recovered_r;
public class SosyComputerDialog : Type2110_U
{
    private Control desktop;
    public SosyComputerDialog(){field13976_A=620;}
    public override void _Ready()
    {
        base._Ready();field13983_A.Hide();
        desktop=new Control {MouseFilter=MouseFilterEnum.Stop};AddChild(desktop);desktop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var font=new SystemFont {FontNames=new string[]{"Liberation Sans","DejaVu Sans"}};
        desktop.Theme=new Theme {DefaultFont=font,DefaultFontSize=22};
        desktop.Theme.SetStylebox("normal","Button",new StyleBoxFlat {BgColor=new Color("ece9d8"),BorderColor=new Color("8a887c"),BorderWidthLeft=1,BorderWidthRight=1,BorderWidthTop=1,BorderWidthBottom=1,CornerRadiusTopLeft=3,CornerRadiusTopRight=3,CornerRadiusBottomLeft=3,CornerRadiusBottomRight=3});
        desktop.Theme.SetStylebox("hover","Button",new StyleBoxFlat {BgColor=new Color("f5f2e5"),BorderColor=new Color("e6b558"),BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});
        desktop.Theme.SetColor("font_color","Button",new Color("171717"));
        var wallpaper=new TextureRect {MouseFilter=MouseFilterEnum.Ignore,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered};
        var source=Image.LoadFromFile("res://assets/app/sosy_xp_wallpaper.png");
        if(source!=null)wallpaper.Texture=ImageTexture.CreateFromImage(source);
        desktop.AddChild(wallpaper);wallpaper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        void Launch(bool pos)
        {
            Method14116_C();
            Type2049_R.Method17870_A(Type841_x.Root,.3f,()=>{
                if(pos){var hud=Type841_x.Root.HudLayer.FindChild("ShopHud",true,false) as ShopHud;hud?.Method17709_a();}
                else new UpgradePanel().Method14110_B();
            });
        }
        var iconImage=new Image();
        iconImage.LoadSvgFromString("<svg xmlns='http://www.w3.org/2000/svg' width='64' height='64'><path d='M7 6h48v35H7z' fill='#d6d4cf' stroke='#303c55' stroke-width='2'/><path d='M12 11h37v24H12z' fill='#063582'/><path d='M14 13h33v20H14z' fill='#38a4ed'/><path d='M14 13h33L14 33z' fill='#8fd9fa'/><path d='M25 42h13v8H25z' fill='#888b8c'/><path d='M17 50h30v5H17z' fill='#cecebd' stroke='#4d5868'/><path d='M3 57h56l4 5H1z' fill='#cecebd' stroke='#4d5868'/></svg>");
        var icon=ImageTexture.CreateFromImage(iconImage);
        Button DesktopIcon(string name,float y,bool pos)
        {
            var b=new Button {Text=name,Icon=icon,VerticalIconAlignment=VerticalAlignment.Top,IconAlignment=HorizontalAlignment.Center,
                Position=new Vector2(25,y),Size=new Vector2(140,118),ExpandIcon=false,Flat=true};
            b.AddThemeColorOverride("font_color",Colors.White);b.AddThemeColorOverride("font_shadow_color",Colors.Black);
            b.AddThemeConstantOverride("shadow_offset_x",1);b.AddThemeConstantOverride("shadow_offset_y",1);
            b.Pressed+=()=>Launch(pos);desktop.AddChild(b);return b;
        }
        DesktopIcon("Lapak POS",24,true);DesktopIcon("Upgrade",160,false);
        var bar=new Panel {MouseFilter=MouseFilterEnum.Stop};desktop.AddChild(bar);bar.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);bar.OffsetTop=-50;
        bar.AddThemeStyleboxOverride("panel",new StyleBoxFlat {BgColor=new Color("245edb"),BorderColor=new Color("5c94ff"),BorderWidthTop=3});
        var start=new Button {Text="start",Position=new Vector2(0,0),Size=new Vector2(140,50)};
        start.AddThemeStyleboxOverride("normal",new StyleBoxFlat {BgColor=new Color("32963b"),CornerRadiusTopRight=15,CornerRadiusBottomRight=15});
        start.AddThemeColorOverride("font_color",Colors.White);start.AddThemeFontSizeOverride("font_size",28);bar.AddChild(start);
        var clock=new Label {Text=Type1077_y.Method10143_A(Type841_x.State?.Minute??720),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        bar.AddChild(clock);clock.SetAnchorsAndOffsetsPreset(LayoutPreset.RightWide);clock.OffsetLeft=-135;
        var logout=new Button {Text="Log off",Position=new Vector2(160,5),Size=new Vector2(120,40)};bar.AddChild(logout);logout.Pressed+=Method14116_C;
        var menu=new PanelContainer {Position=new Vector2(0,-440),Size=new Vector2(370,390),Visible=false};bar.AddChild(menu);
        menu.AddThemeStyleboxOverride("panel",new StyleBoxFlat {BgColor=new Color("f7f7f7"),BorderColor=new Color("245edb"),BorderWidthLeft=3,BorderWidthRight=3,BorderWidthTop=3,BorderWidthBottom=3});
        var list=new VBoxContainer();menu.AddChild(list);
        var user=new Label {Text="  Sosy",CustomMinimumSize=new Vector2(360,65),VerticalAlignment=VerticalAlignment.Center};user.AddThemeColorOverride("font_color",new Color("164da8"));list.AddChild(user);
        foreach(var app in new[]{"Lapak POS","Upgrade"}){var b=new Button {Text=app,CustomMinimumSize=new Vector2(350,70)};string a=app;b.Pressed+=()=>Launch(a=="Lapak POS");list.AddChild(b);}
        var shut=new Button {Text="Turn off computer",CustomMinimumSize=new Vector2(350,55)};shut.Pressed+=Method14116_C;list.AddChild(shut);
        start.Pressed+=()=>menu.Visible=!menu.Visible;
    }
}
