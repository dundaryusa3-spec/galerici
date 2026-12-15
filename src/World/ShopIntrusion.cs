using Godot;
using Recovered_a;

namespace Recovered_d;

public partial class ShopScene
{
    private SosyVisitor visitor;
    private Transform3D originalView;
    private float entranceYaw, nextStep;
    private bool impact, outside;
    private Vector3 approach, pounce;
    private Vector3 rearDoorStart;
    internal bool ReadyForIntrusion => walkInitialized && !FacingCounterCustomer && !chargingCard;

    internal void BeginIntrusion()
    {
        CancelFuseTurn();
        walkPad = Vector2.Zero;
        Visible = true;
        if (!Active)
        {
            Method18972_z();
            Method18919_H(true);
        }
        originalView = Camera.Transform;
        Camera.MakeCurrent();
        visitor = new SosyVisitor(this);
        entranceYaw = field18119_E.RotationDegrees.Y;
        rearDoorStart = backDoor.Position;
        nextStep = .44f;
        impact = false;
        outside = walkPosition.Z < .48f && walkPosition.X < 7.24f;
        // The first shot looks down the customer aisle. Cut to the player
        // only after the intruder crosses the threshold into the shop.
        Vector3 feet = new(walkPosition.X, 0, walkPosition.Z);
        approach = outside ? new(2.06f, 0, .89f) : new(.89f, 0, 1.55f);
        if (!outside && feet.DistanceTo(approach) < 1.65f)
            approach = new(3.8f, 0, 1.35f);
        pounce = feet + (approach - feet).Normalized() * .92f;
        if (outside && feet.DistanceTo(approach) < 1.4f) approach.Z = 1.95f;
        Type841_x.Audio?.Method561_A("door_open", -4f, .68f);
        PlayIntrusion(0, 0);
    }

    internal void PlayIntrusion(float t, float dt)
    {
        blackoutView.Update(true, dt);
        field18119_E.RotationDegrees = new(0, Mathf.Lerp(entranceYaw, field18132_T, Mathf.SmoothStep(0,.31f,t)), 0);
        if (outside)
            backDoor.Position = rearDoorStart.Lerp(new(RearLeft - DoorTravel, 0, DoorTrackZ), Mathf.SmoothStep(.84f,1.5f,t));
        var actor = visitor.Body;
        float lunge = Mathf.SmoothStep(3.24f, 3.79f, t);
        if (t < 1.65f)
        {
            Camera.Position = new(3.37f, 1.48f, 4.27f);
            actor.Position = new Vector3(-1.05f, 0, 4.1f).Lerp(new(1.14f, 0, 4.1f), Mathf.Clamp((t-.14f)/1.51f,0,1));
        }
        else
        {
            var feet = new Vector3(walkPosition.X,0,walkPosition.Z);
            var direction = (approach-feet).Normalized();
            var close = pounce + direction * .74f;
            float step = Mathf.Clamp((t-1.65f)/1.65f,0,1);
            actor.Position = approach.Lerp(close, step).Lerp(pounce,lunge);
            Camera.Position = walkPosition - Vector3.Up * (.18f * Mathf.SmoothStep(3.76f,4.04f,t));
        }
        actor.LookAt(ToGlobal(new Vector3(Camera.Position.X, 0, Camera.Position.Z)),Vector3.Up);
        visitor.Pose(t, lunge);
        Camera.LookAt(visitor.Face - Vector3.Up * (.29f * (1-lunge)), Vector3.Up);
        if (Type841_x.Settings?.ScreenShake != false)
        {
            float amplitude = .008f + .029f * Mathf.SmoothStep(2.6f,3.75f,t);
            Camera.RotateObjectLocal(Vector3.Up, amplitude * Mathf.Sin(97*t));
            Camera.RotateObjectLocal(Vector3.Right, amplitude * Mathf.Cos(73*t));
            Camera.RotateObjectLocal(Vector3.Back, amplitude * Mathf.Sin(55*t));
        }
        if (t >= nextStep && t < 3.37f)
        {
            Type841_x.Audio?.Method561_A("footstep_" + (1 + (int)(t*7)%4), -5f, .66f + t*.09f);
            nextStep = t + .43f - t*.06f;
        }
        if (t > 3.39f && !impact)
        {
            impact = true;
            Type841_x.Audio?.Method561_A("pry_crack", -3f, .61f);
            Type841_x.Audio?.Method561_A("power_down", -6f, .72f);
        }
    }

    internal void EndIntrusion(bool wasVisible)
    {
        visitor.Body.QueueFree();
        visitor = null;
        Camera.Transform = originalView;
        field18119_E.RotationDegrees = new(0, entranceYaw, 0);
        backDoor.Position = rearDoorStart;
        Visible = wasVisible;
        if (!wasVisible) blackoutView.Update(false,0);
    }
}
