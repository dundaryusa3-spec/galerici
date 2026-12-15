using Godot;
using Recovered_a;

namespace Recovered_d;

public partial class ShopScene
{
    private SosyVisitor visitor;
    private Transform3D originalView;
    private float entranceYaw;
    private bool impact, outside;
    private Vector3 rearDoorStart;
    private AudioStreamPlayer growl;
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
        impact = false;
        outside = walkPosition.Z < .48f && walkPosition.X < 7.24f;
        BuildApproach();
        Type841_x.Audio?.Method561_A("door_open", -4f, .68f);
        growl = new AudioStreamPlayer { Stream = MakeGrowl(), Bus = "SFX", VolumeDb = -6f };
        visitor.Body.AddChild(growl);
        PlayIntrusion(0, 0);
    }

    private Curve3D route;
    private int lastHeel;
    private float entryLength, trackLength;
    private Vector3 home, targetFeet;

    private void BuildApproach()
    {
        targetFeet = new(walkPosition.X, 0, walkPosition.Z);
        route = new Curve3D { BakeInterval = .035f };
        route.AddPoint(new(-.93f,0,4.10f));
        route.AddPoint(new(.45f,0,4.10f), Vector3.Left*.42f, Vector3.Right*.52f);
        route.AddPoint(new(1.09f,0,3.36f), Vector3.Back*.5f, Vector3.Forward*.38f);
        entryLength = route.GetBakedLength();
        if (outside || targetFeet.X > 2.12f)
        {
            route.AddPoint(new(1.12f,0,1.89f), Vector3.Back*.42f, Vector3.Forward*.29f);
            if (outside)
            {
                route.AddPoint(new(2.035f,0,.62f), Vector3.Back*.65f, Vector3.Forward*.4f);
                if (targetFeet.Z < -1.65f)
                    route.AddPoint(new(2.065f,0,-.85f), Vector3.Back*.37f, Vector3.Forward*.41f);
            }
            else if (targetFeet.X > 7.25f)
                route.AddPoint(new(7.42f,0,1.21f),Vector3.Left*1.5f,Vector3.Right*.75f);
        }
        route.AddPoint(targetFeet);
        trackLength = route.GetBakedLength();
        home = walkPosition;
        lastHeel = 0;
    }

    internal void PlayIntrusion(float t, float dt)
    {
        blackoutView.Update(true, dt);
        field18119_E.RotationDegrees = new(0, Mathf.Lerp(entranceYaw, field18132_T, Mathf.SmoothStep(.025f,.47f,t)), 0);
        if (outside)
            backDoor.Position = rearDoorStart.Lerp(new(RearLeft - DoorTravel, 0, DoorTrackZ), Mathf.SmoothStep(1.96f,2.67f,t));

        // A single continuous path takes the creature around the counter.
        // The approach slows for a breath before the final burst.
        float entry = Mathf.Min(entryLength,trackLength-1.76f);
        float first = Mathf.Clamp((t-.19f)/1.65f,0,1);
        float chase = Mathf.Clamp((t-1.84f)/2.26f,0,1);
        float gather = Mathf.SmoothStep(3.81f,4.34f,t) - Mathf.SmoothStep(4.34f,4.66f,t);
        float lunge = Mathf.SmoothStep(4.35f,4.89f,t);
        float distance = first*entry + (trackLength-1.74f-entry)*chase*(.76f+.24f*chase) + .74f*lunge;
        var actor = visitor.Body;
        actor.Position = route.SampleBaked(distance);
        Vector3 direction = (route.SampleBaked(distance+.36f) - route.SampleBaked(distance-.31f)).Normalized();
        Vector3 gaze = (targetFeet - actor.Position).Normalized();
        direction = direction.Lerp(gaze, Mathf.SmoothStep(2.88f,4.18f,t)).Normalized();
        actor.LookAt(ToGlobal(actor.Position+direction),Vector3.Up);
        float glance = Mathf.Clamp(direction.SignedAngleTo(gaze, Vector3.Up),-.64f,.64f);
        visitor.Pose(t, lunge, route, distance, gather, glance);

        // From the yard use a short entrance camera shot until the rear
        // doorway opens. In the shop, turn the player's head in place.
        bool remote = outside || targetFeet.X > 7.25f;
        bool doorway = remote && t < 2.66f;
        Camera.Position = doorway ? new(3.37f,1.48f,4.27f) : home;
        Camera.Position -= Vector3.Up * (.34f * Mathf.SmoothStep(4.99f,5.38f,t));
        var focus = visitor.Face.Lerp(ToGlobal(actor.Position + Vector3.Up*1.36f), .83f*(1-lunge));
        var aim = Basis.LookingAt((focus-Camera.GlobalPosition).Normalized(), Vector3.Up);
        float turn = remote ? 1f : Mathf.SmoothStep(0,.56f,t);
        Camera.Basis = originalView.Basis.Orthonormalized().Slerp(aim,turn);
        float hit = Mathf.SmoothStep(4.63f,5.10f,t);
        if (Type841_x.Settings?.ScreenShake != false)
        {
            float amplitude = .004f + .032f * hit + .02f*(1-Mathf.SmoothStep(0,.3f,t));
            Camera.RotateObjectLocal(Vector3.Up, amplitude * Mathf.Sin(97*t));
            Camera.RotateObjectLocal(Vector3.Right, amplitude * Mathf.Cos(73*t));
            Camera.RotateObjectLocal(Vector3.Back, amplitude * Mathf.Sin(55*t) - .22f*hit);
        }
        int heel = Mathf.FloorToInt(distance/SosyVisitor.Stride);
        if (heel != lastHeel && t < 4.35f)
        {
            lastHeel = heel;
            Type841_x.Audio?.Method561_A("footstep_" + (1 + heel%4), -9f+t, .72f + t*.06f);
        }
        if (t > 4.35f && !impact)
        {
            impact = true;
            growl.Play();
            Type841_x.Audio?.Method561_A("pry_crack", -6f, .61f);
            Type841_x.Audio?.Method561_A("power_down", -8f, .72f);
        }
    }

    // A falling, rasping voice with uneven subharmonics, independent of the
    // simulation RNG and mixed through the player's sound-effects volume.
    private static AudioStreamWav MakeGrowl()
    {
        const int rate = 22050;
        byte[] pcm = new byte[rate * 2];
        var noise = new System.Random(1462);
        float phase = 0, breath = 0;
        for (int i = 0; i < rate; i++)
        {
            float t = i / (float)rate;
            float envelope = Mathf.SmoothStep(0, .044f, t) * (1 - Mathf.SmoothStep(.38f, 1, t));
            breath = breath * .69f + .31f * (float)(noise.NextDouble() * 2 - 1);
            float hz = 49 + 78 * Mathf.Exp(-3 * t) + 5 * Mathf.Sin(83 * t) + 14 * breath;
            phase += Mathf.Tau * hz / rate;
            float rasp = Mathf.Sin(phase * 3.02f + 1.9f * Mathf.Sin(phase * .49f));
            float voice = .29f * Mathf.Sin(phase) + .26f * rasp + .21f * Mathf.Sin(phase * 5.1f) + .35f * breath;
            short sample = (short)(30000 * envelope * Mathf.Clamp(voice, -1, 1));
            pcm[i * 2] = (byte)sample;
            pcm[i * 2 + 1] = (byte)(sample >> 8);
        }
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = rate, Data = pcm };
    }

    internal void EndIntrusion(bool wasVisible)
    {
        visitor.Body.QueueFree();
        visitor = null;
        route.Dispose();
        route = null;
        Camera.Transform = originalView;
        field18119_E.RotationDegrees = new(0, entranceYaw, 0);
        backDoor.Position = rearDoorStart;
        Visible = wasVisible;
        if (!wasVisible) blackoutView.Update(false,0);
    }
}
