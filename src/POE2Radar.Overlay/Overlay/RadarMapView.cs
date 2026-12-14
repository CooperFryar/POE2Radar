using System.Numerics;

namespace POE2Radar.Overlay;

/// <summary>Session-local visibility and pan state for the radar's own map.</summary>
internal sealed class RadarMapView
{
    private const float PixelsPerWheelUnit = 64f / 120f;
    private const long FollowDelayMs = 2000;

    private bool _releasedWhileActive;
    private Vector2? _panAnchor;
    private Vector2 _panOffset;
    private long _lastPanAt;

    public bool IsEnabled { get; private set; }

    public void UpdateVisibility(bool keyDown, bool canToggle)
    {
        if (keyDown && canToggle && _releasedWhileActive)
        {
            IsEnabled = !IsEnabled;
            if (!IsEnabled) ResetPan();
        }

        _releasedWhileActive = canToggle && !keyDown;
    }

    public static bool ShouldDraw(bool enabled, bool inGame, bool active, bool gameMapOpen, bool atlasOpen)
        => enabled && inGame && active && !gameMapOpen && !atlasOpen;

    public void Pan(int horizontalDelta, int verticalDelta, bool shift, Vector2 playerGrid, long now)
    {
        float horizontal = horizontalDelta;
        float vertical = verticalDelta;
        if (shift)
        {
            horizontal += vertical;
            vertical = 0;
        }
        if (horizontal == 0 && vertical == 0) return;

        var (anchor, offset) = ProjectFrom(playerGrid, now);
        _panAnchor = anchor;
        _panOffset = offset + new Vector2(-horizontal, vertical) * PixelsPerWheelUnit;
        _lastPanAt = now;
    }

    public (Vector2 Anchor, Vector2 Offset) ProjectFrom(Vector2 playerGrid, long now)
    {
        if (_panAnchor is { } anchor && now - _lastPanAt < FollowDelayMs)
            return (anchor, _panOffset);

        ResetPan();
        return (playerGrid, Vector2.Zero);
    }

    public void ResetPan()
    {
        _panAnchor = null;
        _panOffset = Vector2.Zero;
    }
}
