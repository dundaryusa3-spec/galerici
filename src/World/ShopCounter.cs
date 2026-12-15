using System;
using Godot;
using Recovered_C;
using Recovered_a;
using Recovered_c;

namespace Recovered_d;

public partial class ShopScene
{
    private Tween counterTurn;
    private bool FacingCounterCustomer => IsInstanceValid(counterTurn) && counterTurn.IsValid();

    private bool CanFaceCustomer(Type1279_k visit) =>
        walkInitialized && Active && !IsLoft && !chargingCard && IsInsideTree() && !IsQueuedForDeletion() &&
        Type841_x.Root is { Current: GameRoot.Screen.Shop, Upstairs: false, Transitioning: false } &&
        Game != null && Game.DayActive && Game.CounterVisit == visit && !Type1422_Q.AnyOpen &&
        IsInstanceValid(Camera);

    internal void FaceCounterCustomer(Type1279_k visit, Action onFacing)
    {
        if (visit == null || FacingCounterCustomer || !CanFaceCustomer(visit) || !AtCounter) return;

        // Follow the visible visitor, never the hidden player's navigation path.
        var head = Actors?.Method141_A(visit)
            ?? Layout.Method18698_A("queue_0").field17895_A + Vector3.Up * 1.3f;
        var direction = head - walkPosition;
        float startYaw = walkYaw, startPitch = walkPitch;
        float endYaw = Mathf.Atan2(-direction.X, -direction.Z);
        float endPitch = Mathf.Clamp(Mathf.Atan2(direction.Y, new Vector2(direction.X, direction.Z).Length())
            + SeatedTilt, -.8f, .7f);
        float angle = Mathf.Abs(Mathf.AngleDifference(startYaw, endYaw));
        float duration = Mathf.Lerp(.16f, .45f, angle / Mathf.Pi);
        counterTurn = CreateTween();
        counterTurn.TweenMethod(Callable.From<float>(weight =>
        {
            if (!CanFaceCustomer(visit) || !AtCounter)
            {
                counterTurn.Kill();
                return;
            }
            walkYaw = Mathf.LerpAngle(startYaw, endYaw, weight);
            walkPitch = Mathf.Lerp(startPitch, endPitch, weight);
            Camera.Rotation = new Vector3(walkPitch - SeatedTilt, walkYaw, 0);
        }), 0f, 1f, duration).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        counterTurn.TweenCallback(Callable.From(() =>
        {
            counterTurn = null;
            if (CanFaceCustomer(visit) && AtCounter) onFacing();
        }));
    }
}
