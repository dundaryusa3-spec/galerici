using System;
using Godot;
namespace Recovered_d;
public class SosyJoystick : Control
{
    public const float Diameter = 136f;
    private const float Travel = Diameter * 35f / 110f;
    public Action<Vector2> Changed;
    private Vector2 stick;
    private bool held;
    private int finger=-1;
    public SosyJoystick()
    {
        CustomMinimumSize=Vector2.One * Diameter;
        Size=CustomMinimumSize;
        MouseFilter=MouseFilterEnum.Stop;
        GuiInput += HandleInput;
        Draw += RenderStick;
    }
    private void RenderStick()
    {
        if (!held) return;
        var center=Size*.5f;
        const float scale = Diameter / 110f;
        DrawCircle(center,49*scale,new Color(.09f,.12f,.17f,.28f));
        DrawArc(center,49*scale,0,Mathf.Tau,48,new Color(.93f,.80f,.47f,.65f),2*scale,true);
        DrawCircle(center+stick*Travel,19*scale,new Color(.95f,.85f,.62f,.55f));
        DrawCircle(center+stick*Travel,13*scale,new Color(.22f,.29f,.36f,.95f));
    }
    private void Move(Vector2 pos)
    {
        stick=(pos-Size*.5f)/Travel;
        if(stick.Length()>1)stick=stick.Normalized();
        Changed?.Invoke(stick.Length()<.12f?Vector2.Zero:stick);
        QueueRedraw();
    }
    private void Release(){held=false;finger=-1;stick=Vector2.Zero;Changed?.Invoke(stick);QueueRedraw();}
    private void HandleInput(InputEvent e)
    {
        if(e is InputEventScreenTouch t)
        {if(t.Pressed && finger<0){finger=t.Index;held=true;Move(t.Position);}else if(t.Index==finger)Release();AcceptEvent();}
        else if(e is InputEventScreenDrag d && d.Index==finger){Move(d.Position);AcceptEvent();}
        else if(e is InputEventMouseButton b && b.ButtonIndex==MouseButton.Left)
        {if(b.Pressed){held=true;Move(b.Position);}else Release();AcceptEvent();}
        else if(e is InputEventMouseMotion m && held){Move(m.Position);AcceptEvent();}
    }
}
