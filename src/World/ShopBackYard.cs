using System.Collections.Generic;
using Godot;
using Recovered_a;
using Recovered_b;

namespace Recovered_d;

public partial class ShopScene
{
    private const float RearLeft = 1.36f, RearRight = 2.59f;
    private const float DoorTrackZ = -0.253f, DoorTravel = 1.06f;
    private const float AisleEdge = 0.65f, YardEdge = -0.63f;
    private const float PassageLeft = RearRight - DoorTravel + 0.18f;
    private const float PassageRight = RearRight - 0.18f;
    private Node3D backDoor;
    private bool backDoorOpen, backDoorMoving;
    private OmniLight3D yardLight;
    private StandardMaterial3D yardBulb;

    // Both imported shops have a single continuous rear plaster panel and skirting.
    // Work on the instance before static batching, leaving the menu's shared meshes intact.
    private static void PrepareBackDoorMesh(MeshInstance3D item)
    {
        bool board = item.Name == "S_Wall_Decor";
        if ((!board && item.Name != "S_Walls") || item.Mesh is not ArrayMesh mesh) return;
        var result = new ArrayMesh();
        for (int s = 0; s < mesh.GetSurfaceCount(); s++)
        {
            var arrays = mesh.SurfaceGetArrays(s);
            Vector3[] vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            if (board)
            {
                // The larger shop packs its workshop notices into this mesh as well.
                for (int i = 0; i < vertices.Length; i++)
                {
                    ref Vector3 v = ref vertices[i];
                    if (v.X < 2.4f && v.Z > -0.01f && v.Z < 0.08f)
                    {
                        v.X = 0.68f + (v.X - 1.45f) * 0.64f;
                        v.Y = 1.67f + (v.Y - 1.75f) * 0.64f;
                    }
                }
                arrays[(int)Mesh.ArrayType.Vertex] = vertices;
            }
            else
            {
                var index = arrays[(int)Mesh.ArrayType.Index];
                int[] indices = index.VariantType == Variant.Type.Nil ? null : index.AsInt32Array();
                int count = indices?.Length ?? vertices.Length;
                var kept = new List<int>(count);
                for (int t = 0; t < count; t += 3)
                {
                    int i = indices?[t] ?? t, j = indices?[t+1] ?? t+1, k = indices?[t+2] ?? t+2;
                    Vector3 lo = vertices[i].Min(vertices[j]).Min(vertices[k]);
                    Vector3 hi = vertices[i].Max(vertices[j]).Max(vertices[k]);
                    if (lo.Z >= -0.22f && hi.Z <= 0.03f && lo.X < RearLeft && hi.X > RearRight)
                        continue;
                    kept.Add(i);
                    kept.Add(j);
                    kept.Add(k);
                }
                if (kept.Count == 0) continue;
                arrays[(int)Mesh.ArrayType.Index] = kept.ToArray();
            }
            int destination = result.GetSurfaceCount();
            result.AddSurfaceFromArrays(mesh.SurfaceGetPrimitiveType(s), arrays);
            result.SurfaceSetMaterial(destination, mesh.SurfaceGetMaterial(s));
            result.SurfaceSetName(destination, mesh.SurfaceGetName(s));
        }
        item.Mesh = result;
    }

    private void BuildBackYard()
    {
        var yard = new Node3D { Name = "ServiceYard" };
        AddChild(yard);
        static StandardMaterial3D Paint(string hex) => new() {AlbedoColor = new Color(hex), Roughness = 0.85f};
        var plaster = Paint("d6c5a6");
        var trim = Paint("345456");
        var steel = Paint("424b4c");
        var concrete = Paint("a89d8c");
        var coping = Paint("8a7563");
        var oak = Paint("a67449");
        void Box(string name, Vector3 position, Vector3 size, Material material)
        {
            yard.AddChild(new MeshInstance3D {
                Name = name, Position = position, Mesh = new BoxMesh { Size = size },
                MaterialOverride = material
            });
        }
        void Prop(string path, Vector3 position, float yaw)
        {
            var node = Type1080_A.Method10167_A("res://assets/models/" + path + ".glb");
            if (node == null) return;
            node.Position = position;
            node.Rotation = new Vector3(0f, yaw, 0f);
            yard.AddChild(node);
        }

        // Close the rest of the imported rear span, leaving the door aperture clear.
        foreach (var (left,right) in new[] { (0f, RearLeft), (RearRight, 6.4f) })
        {
            float x = (left + right) * 0.5f;
            Box("RearWall", new(x,1.5f,-0.1f), new(right-left,3f,0.2f), plaster);
            Box("RearTrim", new(x,0.055f,0.011f), new(right-left,0.11f,0.022f), trim);
        }
        Box("Lintel", new(1.975f,2.6f,-0.1f), new(RearRight-RearLeft,0.8f,0.2f), plaster);
        Box("Threshold", new(1.975f,-0.01f,-0.14f), new(1.25f,0.026f,0.30f), steel);
        foreach (float x in new[] { RearLeft, RearRight })
            Box("Jamb", new(x,1.1f,-0.086f), new(0.085f,2.2f,0.23f), trim);
        Box("DoorHeader", new(1.975f,2.2f,-0.086f), new(1.32f,0.10f,0.23f), trim);
        Box("Track", new(1.45f,2.19f,-0.277f), new(2.53f,0.10f,0.154f), steel);
        Box("RainHood", new(1.45f,2.31f,-0.43f), new(2.76f,0.065f,0.51f), trim);
        backDoor = Type1080_A.Method10167_A("res://assets/models/arch/door_leaf.glb");
        if (backDoor == null)
        {
            backDoor = new Node3D();
            backDoor.AddChild(new MeshInstance3D {
                Position = new(0.5f,1.08f,0f), Mesh = new BoxMesh { Size = new(1f,2.16f,0.045f) },
                MaterialOverride = trim
            });
        }
        backDoor.Name = "SlidingServiceDoor";
        (backDoor.FindChild("Sign", true, false) as Node3D)?.Hide();
        backDoor.Position = new(RearLeft,0f,DoorTrackZ);
        backDoor.Scale = new(RearRight-RearLeft,1f,1f);
        yard.AddChild(backDoor);
        if (!Layout.IsKios)
        {
            Box("WorkshopCeiling", new(9.5f,3.04f,0.68f), new(6.12f,0.08f,7.78f), plaster);
            Box("WorkshopSide", new(12.48f,1.5f,0.7f), new(0.16f,3f,7.4f), plaster);
            Box("WorkshopEnd", new(9.48f,1.5f,4.48f), new(6.14f,3f,0.16f), plaster);
            Box("WorkshopCorner", new(6.47f,1.5f,5.44f), new(0.14f,3f,1.88f), plaster);
        }

        Box("PavingBase", new(3.1f,-0.104f,-2.44f), new(6.2f,0.18f,4.5f), coping);
        // Repeated pavers share one mesh and one draw call.
        var stones = new MultiMesh {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = new BoxMesh { Size = new(0.611f,0.024f,0.542f) },
            InstanceCount = 80
        };
        for (int row = 0; row < 8; row++)
        for (int col = 0; col < 10; col++)
        {
            int id = row*10+col;
            stones.SetInstanceTransform(id, new Transform3D(Basis.Identity, new(0.31f+col*0.62f,-0.015f,-0.475f-row*0.55f)));
            stones.SetInstanceColor(id, new Color("b8ac97").Darkened((id*17%13)*0.008f));
        }
        yard.AddChild(new MultiMeshInstance3D {
            Name = "Paving", Multimesh = stones,
            MaterialOverride = new StandardMaterial3D { VertexColorUseAsAlbedo = true, Roughness = 0.96f }
        });
        Box("ServiceWall", new(3.1f,1.24f,-4.66f), new(6.2f,2.52f,0.16f), concrete);
        Box("ServiceCoping", new(3.1f,2.52f,-4.66f), new(6.32f,0.09f,0.24f), coping);
        Box("ServicePlinth", new(3.1f,0.18f,-4.55f), new(6.2f,0.38f,0.07f), trim);
        foreach (float x in new[] {0.12f, 1.1f, 3.38f, 6.08f})
            Box("Pillar", new(x,1.25f,-4.54f), new(0.17f,2.5f,0.16f), coping);
        Box("Boundary", new(6.105f,1.25f,-2.4f), new(0.17f,2.5f,4.45f), concrete);
        Box("BoundaryCap", new(6.105f,2.52f,-2.4f), new(0.25f,0.09f,4.45f), coping);
        for (int i = 0; i <= 4; i++)
            Box("FencePost", new(0.06f,0.89f,-0.18f-i*1.10f), new(0.11f,1.8f,0.11f), steel);
        for (int i = 0; i < 8; i++)
            Box("FenceRail", new(0.124f,0.14f+i*0.217f,-2.38f), new(0.034f,0.154f,4.45f), oak);
        Prop("arch/outdoor_bench", new(4.47f,0f,-4.27f), 0f);
        Prop("front/plant_pot", new(5.61f,0f,-4.16f), -0.7f);
        Prop("front/plant_pot", new(0.49f,0f,-4.18f), 0.2f);
        Prop("front/plant_pot", new(5.63f,0f,-0.64f), 0.58f);
        Prop("front/doormat", new(1.97f,0.003f,-0.63f), 0f);

        yardBulb = Paint("f6e1be");
        yardBulb.Emission = new Color("ffdea2");
        Box("Sconce", new(3.05f,2.14f,-0.27f), new(0.24f,0.31f,0.14f), steel);
        Box("LampGlass", new(3.05f,2.14f,-0.36f), new(0.18f,0.22f,0.062f), yardBulb);
        yardLight = new OmniLight3D {
            Name = "YardLamp", Position = new(3.05f,2.07f,-0.59f),
            LightColor = new Color("ffe0a8"), OmniRange = 5.3f, LightSpecular = 0.25f
        };
        yard.AddChild(yardLight);
        UpdateBackYardLight();
    }

    private void UpdateBackYardLight()
    {
        if (yardLight == null || Game == null) return;
        bool on = !Game.OutageNow && (LookMinute < 390f || LookMinute >= 1035f || Game.Raining);
        if (yardLight.Visible != on) yardLight.Visible = on;
        if (yardBulb.EmissionEnabled != on) yardBulb.EmissionEnabled = on;
    }

    private bool TryBackDoor(InputEvent e)
    {
        if (!WalkAllowed || backDoor == null || backDoorMoving) return false;
        Vector2 click;
        if (e is InputEventScreenTouch { Pressed:true } touch) click = touch.Position;
        else if (e is InputEventMouseButton { Pressed:true, ButtonIndex:MouseButton.Left } mouse) click = mouse.Position;
        else return false;
        Vector3 ray = Camera.ProjectRayNormal(click);
        if (Mathf.Abs(ray.Z) < 0.001f) return false;
        float distance = (DoorTrackZ - walkPosition.Z) / ray.Z;
        if (distance <= 0f || distance > 2.6f) return false;
        Vector3 hit = walkPosition + ray * distance;
        if (hit.Y < 0f || hit.Y > 2.22f || hit.X < backDoor.Position.X - 0.05f ||
            hit.X > backDoor.Position.X + RearRight - RearLeft + 0.05f) return false;
        if (walkPosition.Z > 0f)
        {
            float jambX = (walkPosition - ray * (walkPosition.Z / ray.Z)).X;
            if (jambX < RearLeft-0.05f || jambX > RearRight+0.05f) return false;
        }
        GetViewport().SetInputAsHandled();
        // Never trap someone in the frame, even when the door is operated from outside.
        if (walkPosition.Z > YardEdge && walkPosition.Z < AisleEdge) return true;
        bool opening = !backDoorOpen;
        backDoorMoving = true;
        backDoorOpen = false;
        Type841_x.Audio?.Method561_A(opening ? "door_open" : "door_close", -8f);
        var tween = CreateTween();
        tween.TweenProperty(backDoor, "position:x", opening ? RearLeft - DoorTravel : RearLeft, 0.55)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenCallback(Callable.From(() => { backDoorOpen = opening; backDoorMoving = false; }));
        return true;
    }

    private Vector3 ClampBackYard(Vector3 from, Vector3 next, Vector3 bench)
    {
        // Resolve X first, then Z, so pressing diagonally slides along a jamb or a wall.
        // The expanded workshop lies beside the yard at the same negative Z coordinates.
        const float workshopEdge = 7.24f;
        bool workshop = !Layout.IsKios && from.X >= workshopEdge;
        bool outside = !workshop && from.Z <= YardEdge;
        if (outside)
            next.X = Mathf.Clamp(next.X, 0.82f, 5.34f);
        else if (from.Z < AisleEdge && !workshop)
            next.X = Mathf.Clamp(next.X, PassageLeft, PassageRight);
        else
            next.X = Mathf.Clamp(next.X, from.Z < AisleEdge ? workshopEdge : 1.05f, Mathf.Max(6.2f, bench.X + 0.5f));

        bool passage = backDoorOpen && next.X >= PassageLeft && next.X <= PassageRight;
        if (!Layout.IsKios && next.X >= workshopEdge)
            next.Z = Mathf.Clamp(next.Z, bench.Z-0.28f, 2.05f);
        else if (outside || passage)
            next.Z = Mathf.Clamp(next.Z, -4.05f, passage ? 2.05f : YardEdge);
        else
            next.Z = Mathf.Clamp(next.Z, AisleEdge, 2.05f);
        return next;
    }
}
