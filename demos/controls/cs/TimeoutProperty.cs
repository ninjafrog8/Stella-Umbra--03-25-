using Godot;
using System;
using System.Threading.Tasks;

public partial class TimeoutProperty : RefCounted
{
    private readonly float _timeoutTime;
    private readonly Node _anyNode;

    public bool IsActive { get; private set; }
    public Variant Data { get; private set; }

    private Callable _onTimeout;
    private float _elapsed = -1.0f;
    private long _highestId = 0;

    public TimeoutProperty(float timeout, Node anyNode)
    {
        _timeoutTime = timeout;
        _anyNode = anyNode;
        Deactivate();
    }

    public void Activate(Variant data = default, Callable onTimeout = default)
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
            _onTimeout.Call();
            /*if (_onTimeout.IsValid)
            {
                _onTimeout.Call();
            }*/
            Deactivate();
        }
    }

    public virtual void Deactivate()
    {
        IsActive = false;
        _elapsed = -1.0f;
        Data = default;
        _onTimeout = default;
    }
    
    /// <summary>
    /// A nested class for Coyote Time, mirroring the structure from the original GDScript.
    /// </summary>
    public partial class CoyoteTimeTimeout : TimeoutProperty
    {
        public enum Surface { None, Floor, Wall }

        public CoyoteTimeTimeout(float timeout, Node anyNode) : base(timeout, anyNode)
        {
        }
        
        /// <summary>
        /// A type-safe overload for activating the coyote time timer.
        /// </summary>
        public void Activate(Surface surface, Callable onTimeout = default)
        {
             base.Activate((int)surface, onTimeout);
        }

        public override void Deactivate()
        {
            base.Deactivate();
            Data = (int)Surface.None;
        }

        public bool WasWall()
        {
            return IsActive && Data.VariantType == Variant.Type.Int && (Surface)Data.AsInt32() == Surface.Wall;
        }

        public bool WasFloor()
        {
            return IsActive && Data.VariantType == Variant.Type.Int && (Surface)Data.AsInt32() == Surface.Floor;
        }
    }
}