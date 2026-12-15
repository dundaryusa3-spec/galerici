using Godot;

namespace Recovered_A;

public interface Type294_X
{
	bool Live { get; }

	Rect2? Target { get; }

	Rect2? DragFrom { get; }

	string Label { get; }

	Vector2? Side { get; }

	float CardBottom { get; }

	bool Framed => false;

	bool FrameOnly => false;
}
