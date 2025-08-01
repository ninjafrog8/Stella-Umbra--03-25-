using Godot;
using System;
using System.Threading.Tasks;

public abstract partial class TimeoutProperty <T>: RefCounted where T : struct
{
    public float _timeoutTime;
    public Node _anyNode;

    public bool IsActive { get; set; }
    public T Data { get; set; }

    public Callable? _onTimeout;
    public float _elapsed = -1.0f;
    public long _highestId = 0;

    public TimeoutProperty(float timeout, Node anyNode)
    {
        _timeoutTime = timeout;
        _anyNode = anyNode;
        Deactivate();
    }

    public virtual void Activate(T data = default, Callable? onTimeout = null)
    {
        _elapsed = 0.0f;
        IsActive = true;
        Data = data;
        _onTimeout = onTimeout;

        // Asynchronously run the timer logic without blocking the caller.
        _ = AwaitDeactivationAsync();
    }

    private async Task AwaitDeactivationAsync()
    {
        // Get a unique ID for this activation to prevent conflicts if Activate is called again quickly.
        _highestId++;
        long id = _highestId;

        while (IsActive && _elapsed < _timeoutTime)
        {
            if (id < _highestId)
            {
                // A newer activation has superseded this one.
                return;
            }

            if (IsInstanceValid(_anyNode))
            {
                _elapsed += (float)_anyNode.GetProcessDeltaTime();
                await _anyNode.ToSignal(_anyNode.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            else
            {
                // The associated node is no longer valid, so we must stop.
                IsActive = false;
                break;
            }
        }
        
        // Ensure this is the most recent activation and it wasn't manually deactivated before completing.
        if (IsActive && id == _highestId)
        {
            if (_onTimeout.HasValue)
            {
                _onTimeout.Value.Call();
            }
            Deactivate();
        }
    }

    public virtual void Deactivate()
    {
        IsActive = false;
        _elapsed = -1.0f;
        Data = default;
        _onTimeout = null;
    }
}


public partial class BasicTimeoutProperty : TimeoutProperty<Variant>
{
    public BasicTimeoutProperty(float timeout, Node anyNode) : base(timeout, anyNode) {}
}
    
/// <summary>
/// A nested class for Coyote Time, mirroring the structure from the original GDScript.
/// </summary>
public partial class CoyoteTimeTimeout : TimeoutProperty<CoyoteTimeTimeout.Surface>
{
    public enum Surface { None, Floor, Wall }

    public CoyoteTimeTimeout(float timeout, Node anyNode) : base(timeout, anyNode) {}
        
    /// <summary>
    /// A type-safe overload for activating the coyote time timer.
    /// </summary>
    public override void Activate(Surface surface, Callable? onTimeout = null)
    {
        base.Activate(surface, onTimeout);
    }

    public override void Deactivate()
    {
        base.Deactivate();
        Data = Surface.None;
    }

    public bool WasWall()
    {
        return IsActive && Data == Surface.Wall;
    }

    public bool WasFloor()
    {
        return IsActive && Data == Surface.Floor;
    }
}