using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Recovered_a;
using Recovered_B;
using Recovered_C;
using Recovered_c;
using Recovered_D;
using Recovered_k;
using Recovered_m;
using ServisJaya;
using Paper = Recovered_c.Type1419_p;

namespace Recovered_r;

public sealed class SosyNotebookDialog : Type2110_U
{
    private const int PageCount = 8;
    private static readonly Vector2 PaperSize = new(960, 440);
    private static readonly Color BlueInk = new("#183C84");
    private sealed record Stroke(Vector2[] Points, float Width);
    private readonly List<Stroke> ink = new();
    private readonly List<Stroke[]> undo = new();
    private readonly List<Vector2> path = new();
    private readonly Type1446_h[] tabs = new Type1446_h[3];
    private readonly Control[] pages = new Control[3];
    private Control paper, live;
    private Type1446_h pen, eraser, restore, clear, previous, next;
    private Label status, pageLabel;
    private Timer delay;
    private int page = 1;
    private int? pointer;
    private bool erasing, dirty, readable;
    private float width;
    private Vector2 last;
    private Stroke[] before;
    private string NotesPath => ProjectSettings.GlobalizePath($"user://sosy-notes-{page}.ink");
    private Vector2 PaperScale => paper.Size / PaperSize;

    public SosyNotebookDialog()
    {
        field13976_A = 1040;
        field13979_A = "paper_rustle";
    }

    protected override void Virtual_A(VBoxContainer box)
    {
        var state = Type841_x.State;
        var open = state.Tickets.Where(t => t.IsActive).OrderBy(t => t.DueDay).ThenBy(t => t.DueMinute).ToArray();
        var past = state.Tickets.Where(t => t.State is TicketState.Delivered or TicketState.Cancelled)
            .OrderByDescending(t => t.No).ToArray();
        var title = Paper.Method14071_A("WORKSHOP NOTEBOOK", 38, Paper.field13939_C, false, HorizontalAlignment.Left, true);
        status = Paper.Method14071_A($"Day {state.Day}  ·  {TimeOfDay(state.Minute)}", 23, Paper.field13940_c, true);
        var close = Paper.Method14075_A("Close", BtnStyle.Cream, 26, Method14116_C);
        box.AddChild(Paper.Method14077_A(14, Type1613_A.Method15105_A(Type1472_V.Kind.List, 54), title,
            Paper.Method14080_A(0, 0, true), status, close));

        var tabRow = Paper.Method14077_A(14);
        box.AddChild(tabRow);
        string[] names = { "My notes", $"Open jobs ({open.Length})", $"History ({past.Length})" };
        for (int i = 0; i < names.Length; i++)
        {
            int index = i;
            tabs[i] = Paper.Method14075_A(names[i], BtnStyle.Cream, 26, () => ShowPage(index));
            tabs[i].SizeFlagsHorizontal = SizeFlags.ExpandFill;
            tabRow.AddChild(tabs[i]);
        }

        pages[0] = NotesPage();
        pages[1] = TicketList(open, "No open repair tickets.");
        pages[2] = TicketList(past, "No delivered or cancelled tickets.");

        foreach (var page in pages) box.AddChild(page);
        LoadPage();
        ShowPage(0);
        Resized += FitPages;
        FitPages();
    }

    private void ShowPage(int index)
    {
        FinishStroke();
        SaveNotes();
        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i].Style = i == index ? BtnStyle.Yellow : BtnStyle.Cream;
            pages[i].Visible = i == index;
        }

        FitPages();
    }

    private void FitPages()
    {
        var view = GetViewportRect().Size;
        float sheetWidth = Math.Clamp(view.X - 90, 800, 1040);
        field13983_A.CustomMinimumSize = new Vector2(sheetWidth, 0);
        float height = Math.Clamp(view.Y - 285, 300, 550);
        foreach (var pageView in pages) pageView.CustomMinimumSize = new Vector2(0, height);
    }

    private static string Money(long value) => Type1077_y.Method10139_A(value);
    private static string TimeOfDay(float minute) => Type1077_y.Method10143_A(minute);
    private static string Stamp(int day, float minute) => $"Day {day}, {TimeOfDay(minute)}";

    private static ScrollContainer TicketList(Type863_A[] tickets, string emptyText)
    {
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var rows = Paper.Method14078_a(10);
        rows.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(rows);
        if (tickets.Length == 0)
            rows.AddChild(Paper.Method14071_A(emptyText, 26, Paper.field13940_c, false, HorizontalAlignment.Center));
        foreach (var ticket in tickets)
        {
            var row = Paper.Method14082_A(Paper.field13936_a, 10, 15);
            row.MouseFilter = MouseFilterEnum.Pass;
            var text = Paper.Method14078_a(4);
            row.AddChild(text);
            rows.AddChild(row);
            string device = Type870_c.Method6855_b(ticket.Device?.Name ?? ticket.DeviceId);
            string name = ticket.Customer?.Name;
            if (!string.IsNullOrWhiteSpace(name)) device += "  ·  " + name;
            var heading = Paper.Method14073_A(Type1077_y.Method10145_A(ticket.No) + "   " + device, 28, Paper.field13939_C, true);
            heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            string stage = ticket.State switch
            {
                TicketState.InRepair => "In repair",
                TicketState.Repaired => "Ready for pickup",
                TicketState.Failed => "Repair failed",
                _ => ticket.State.ToString()
            };
            text.AddChild(Paper.Method14077_A(10, heading, Paper.Method14071_A(stage, 24, Paper.field13951_I, true)));
            string dates = ticket.AcceptedDay > 0 ? "Accepted " + Stamp(ticket.AcceptedDay, ticket.AcceptedMinute) : "";
            string when = ticket.FinishedDay > 0 ? "Finished " + Stamp(ticket.FinishedDay, ticket.FinishedMinute)
                : !ticket.IsActive ? "" : ticket.Rush ? "Rush deadline " + Stamp(ticket.RushDay, ticket.RushMinute)
                : ticket.DueDay > 0 ? "Due " + Stamp(ticket.DueDay, ticket.DueMinute) : "";
            if (when != "") dates += (dates == "" ? "" : "   ·   ") + when;
            if (dates != "") text.AddChild(Paper.Method14073_A(dates, 22, Paper.field13940_c));
            text.AddChild(Paper.Method14073_A(PaymentLine(ticket), 24, Paper.field13951_I, true));
        }
        return Paper.Method14084_A(scroll);
    }

    private static string PaymentLine(Type863_A ticket)
    {
        var pc = ticket.Pc;
        long advance = ticket.AdvancePaid + (pc is { Own: false } ? pc.Deposit : 0);
        string method = ticket.PaymentMethod is "Cash" or "Card" ? " (" + ticket.PaymentMethod + ")" : "";
        string paid = "Advance " + Money(advance) + method;
        if (!ticket.IsActive)
        {
            // Closed tickets retain the quote and any advance, not the final settlement amount.
            string history = "Quote " + Money(ticket.Price);
            if (advance > 0) history += "   ·   " + paid;
            if (ticket.Tip > 0) history += "   ·   Tip " + Money(ticket.Tip);
            return history + (ticket.State == TicketState.Delivered ? "   ·   Settled" : "   ·   Closed");
        }

        // Mirror the pickup rules, excluding future tips and parts that have not been billed.
        bool failed = ticket.State == TicketState.Failed;
        long cost = ticket.Price;
        if (pc is { Own: true })
            return "Shelf price " + Money(failed ? Type1218_G.Method12192_a((long)(pc.Ask * 0.6f), 5000) : pc.Ask);
        if (pc != null) cost = pc.Billed + (failed ? 0 : pc.Fee);
        else if (failed || ticket.IsWarranty) cost = 0;
        else if (ticket.Rush && (ticket.FinishedDay > 0 ? !Type1218_G.Method11680_B(ticket) : Type841_x.Sim.Method11681_b(ticket)))
            cost = Type1218_G.Method12192_a((long)(cost * 0.5f), 5000);

        long balance = cost - advance;
        string remainder = balance < 0 ? "Refund " + Money(-balance) : "Due " + Money(balance);
        if (balance < 0 && pc != null && ticket.State is TicketState.Queued or TicketState.InRepair)
            remainder = "Deposit credit " + Money(-balance);
        return (ticket.IsWarranty ? "Warranty" : "Current bill " + Money(cost)) + "   ·   " + paid + "   ·   " + remainder;
    }

    private VBoxContainer NotesPage()
    {
        pen = Paper.Method14075_A("Pen", BtnStyle.Yellow, 24, () => SelectPen(false));
        eraser = Paper.Method14075_A("Eraser", BtnStyle.Cream, 24, () => SelectPen(true));
        restore = Paper.Method14075_A("Undo", BtnStyle.Cream, 24, Undo);
        clear = Paper.Method14075_A("Clear", BtnStyle.Cream, 24, ClearPage);
        previous = Paper.Method14075_A("<", BtnStyle.Cream, 25, () => TurnPage(-1));
        next = Paper.Method14075_A(">", BtnStyle.Cream, 25, () => TurnPage(1));
        pageLabel = Paper.Method14071_A("", 24, Paper.field13940_c, true);
        var toolbar = Paper.Method14077_A(10, pen, eraser, restore, clear, Paper.Method14080_A(0, 0, true),
            previous, pageLabel, next);
        paper = new Control { MouseFilter = MouseFilterEnum.Stop, ClipContents = true, SizeFlagsVertical = SizeFlags.ExpandFill };
        live = new Control { MouseFilter = MouseFilterEnum.Ignore };
        paper.AddChild(live);
        Paper.Method14083_A(live);
        paper.Draw += DrawPage;
        live.Draw += () => { if (!erasing && path.Count > 0) DrawInk(live, Smooth(), width); };
        paper.GuiInput += HandlePen;
        paper.Resized += () => { paper.QueueRedraw(); live.QueueRedraw(); };
        delay = new Timer { OneShot = true, WaitTime = 0.25 };
        delay.Timeout += SaveNotes;
        paper.AddChild(delay);
        return Paper.Method14078_a(12, toolbar, paper);
    }

    private void DrawPage()
    {
        paper.DrawSetTransform(Vector2.Zero, 0, PaperScale);
        paper.DrawRect(new Rect2(Vector2.Zero, PaperSize), Paper.field13936_a);
        for (int y = 44; y < PaperSize.Y; y += 40)
            paper.DrawLine(new Vector2(0, y), new Vector2(PaperSize.X, y), new Color("#B6C6C0"), 1.3f, true);
        paper.DrawLine(new Vector2(62, 0), new Vector2(62, PaperSize.Y), new Color("#DDA995"), 2, true);
        foreach (var stroke in ink) DrawInk(paper, stroke.Points, stroke.Width);
    }

    private void DrawInk(Control surface, Vector2[] points, float thickness)
    {
        surface.DrawSetTransform(Vector2.Zero, 0, PaperScale);
        if (points.Length > 1) surface.DrawPolyline(points, BlueInk, thickness, true);
        surface.DrawCircle(points[0], thickness / 2, BlueInk, true, -1, true);
        if (points.Length > 1) surface.DrawCircle(points[^1], thickness / 2, BlueInk, true, -1, true);
    }

    private Vector2[] Smooth()
    {
        // Cut sharp sampling corners while preserving the exact start and tip of the pen.
        if (path.Count < 3) return path.ToArray();
        var points = new Vector2[path.Count * 2];
        points[0] = path[0];
        points[^1] = path[^1];
        for (int i = 1; i < path.Count; i++)
        {
            points[i * 2 - 1] = path[i - 1].Lerp(path[i], 0.25f);
            points[i * 2] = path[i - 1].Lerp(path[i], 0.75f);
        }
        return points;
    }

    private void HandlePen(InputEvent e)
    {
        if (!readable || IsClosing || e.Device == InputEvent.DeviceIdEmulation) return;
        switch (e)
        {
            case InputEventScreenTouch tap:
                Contact(tap.Index, tap.Pressed && !tap.Canceled, tap.Position);
                break;
            case InputEventScreenDrag drag when pointer == drag.Index:
                MovePen(drag.Position, drag.Pressure);
                break;
            case InputEventMouseButton mouse when mouse.ButtonIndex == MouseButton.Left:
                Contact(-1, mouse.Pressed, mouse.Position);
                break;
            case InputEventMouseMotion motion when pointer == -1:
                MovePen(motion.Position, motion.Pressure);
                break;
            default:
                return;
        }
        paper.AcceptEvent();
    }

    private void Contact(int id, bool pressed, Vector2 position)
    {
        if (pressed && pointer == null)
        {
            pointer = id;
            before = ink.ToArray();
            width = 3.8f;
            MovePen(position, 0);
        }
        else if (!pressed && pointer == id) FinishStroke();
    }

    private void MovePen(Vector2 position, float pressure)
    {
        Vector2 point = (position / PaperScale).Clamp(Vector2.Zero, PaperSize);
        if (erasing)
        {
            // Erase a whole pen stroke, including those crossed between two sparse touch events.
            Vector2 start = path.Count > 0 ? last : point;
            int steps = Math.Max(1, Mathf.CeilToInt(start.DistanceTo(point) / 10));
            for (int step = 1; step <= steps; step++)
            {
                Vector2 center = start.Lerp(point, (float)step / steps);
                if (ink.RemoveAll(stroke => Hits(stroke.Points, center)) > 0) paper.QueueRedraw();
            }
        }
        else
        {
            if (path.Count > 0 && point.DistanceSquaredTo(last) < 1) return;
            if (pressure > 0) width = Mathf.Lerp(width, 2.5f + 3 * pressure, 0.25f);
            live.QueueRedraw();
        }
        path.Add(point);
        last = point;
    }

    private static bool Hits(Vector2[] line, Vector2 center)
    {
        const float radiusSquared = 14 * 14;
        if (line[0].DistanceSquaredTo(center) <= radiusSquared) return true;
        for (int i = 1; i < line.Length; i++)
            if (Geometry2D.GetClosestPointToSegment(center, line[i - 1], line[i]).DistanceSquaredTo(center) <= radiusSquared)
                return true;
        return false;
    }

    private void FinishStroke()
    {
        if (pointer == null) return;
        pointer = null;
        if (!erasing && path.Count > 0) ink.Add(new Stroke(Smooth(), width));
        path.Clear();
        live.QueueRedraw();
        if (ink.Count != before.Length) Record(before);
        before = null;
    }

    private void SelectPen(bool erase)
    {
        FinishStroke();
        erasing = erase;
        pen.Style = erase ? BtnStyle.Cream : BtnStyle.Yellow;
        eraser.Style = erase ? BtnStyle.Yellow : BtnStyle.Cream;
    }

    private void ClearPage()
    {
        FinishStroke();
        if (ink.Count == 0) return;
        var snapshot = ink.ToArray();
        ink.Clear();
        Record(snapshot);
    }

    private void Record(Stroke[] snapshot)
    {
        if (undo.Count == 24) undo.RemoveAt(0);
        undo.Add(snapshot);
        Changed();
    }

    private void Undo()
    {
        FinishStroke();
        if (undo.Count == 0) return;
        ink.Clear();
        ink.AddRange(undo[^1]);
        undo.RemoveAt(undo.Count - 1);
        Changed();
    }

    private void Changed()
    {
        dirty = true;
        delay.Start();
        Refresh();
    }

    private void Refresh()
    {
        restore.Disabled = undo.Count == 0;
        clear.Disabled = ink.Count == 0;
        previous.Disabled = page == 1;
        next.Disabled = page == PageCount;
        pageLabel.Text = $"Page {page} / {PageCount}";
        paper.QueueRedraw();
    }

    private void TurnPage(int direction)
    {
        FinishStroke();
        SaveNotes();
        if (dirty) return;
        page = Math.Clamp(page + direction, 1, PageCount);
        LoadPage();
    }

    // A page is stored independently as a versioned stream of vector strokes.
    private void LoadPage()
    {
        ink.Clear();
        undo.Clear();
        readable = true;
        status.Text = $"Day {Type841_x.State.Day}  ·  {TimeOfDay(Type841_x.State.Minute)}";
        try
        {
            if (File.Exists(NotesPath))
            {
                using var reader = new BinaryReader(File.OpenRead(NotesPath));
                if (reader.ReadInt32() != 1) throw new InvalidDataException();
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    float thickness = reader.ReadSingle();
                    int length = reader.ReadInt32();
                    if (!(thickness > 0 && thickness < 32) || length < 1 || length > 1000000 ||
                        length * 8L > reader.BaseStream.Length - reader.BaseStream.Position) throw new InvalidDataException();
                    var points = new Vector2[length];
                    for (int i = 0; i < length; i++)
                        points[i] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                    ink.Add(new Stroke(points, thickness));
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            ink.Clear();
            readable = false;
            status.Text = "Page unavailable";
        }
        Refresh();
    }

    private void SaveNotes()
    {
        delay.Stop();
        if (!dirty) return;
        try
        {
            string file = NotesPath;
            using (var writer = new BinaryWriter(File.Create(file + ".tmp")))
            {
                writer.Write(1);
                foreach (var stroke in ink)
                {
                    writer.Write(stroke.Width);
                    writer.Write(stroke.Points.Length);
                    foreach (var point in stroke.Points)
                    {
                        writer.Write(point.X);
                        writer.Write(point.Y);
                    }
                }
            }
            File.Move(file + ".tmp", file, true);
            dirty = false;
            status.Text = "Saved on this device";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            status.Text = "Could not save page";
        }
    }

    protected override void Virtual_A()
    {
        FinishStroke();
        SaveNotes();
    }
}
