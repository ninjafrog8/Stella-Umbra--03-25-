using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
    public static Player RealPlayer;
    
    private HandleMovement _handleMovement;
    private LedgeVault _ledgeVault;
    private HandleInteraction _handleInteraction;

    public bool Real = true;

    public PlayerAutoload PlayerAutoload;

    public Area2D RopeClimb;

    public override void _Ready()
    {
        GetNode<Sprite2D>("Pointer").Visible = Real;

        if (!Real)
        {
            GetNode<Camera2D>("Camera2D").QueueFree();
            return;
        }
        
        RealPlayer = this;
        AnimationPlayer a = GetNode<AnimationPlayer>("Pointer/AnimationPlayer");
        a.Play("pointer");
        
        RopeClimb = GetNode<Area2D>("RopeClimb");
        PlayerAutoload = GetNode<PlayerAutoload>("/root/PlayerAutoload");
        
        _handleMovement = new HandleMovement(this);
        _ledgeVault = new LedgeVault(this);
        _handleInteraction = new HandleInteraction(this);

        this.AddToGroup("player");
    }

    public override void _Process(double delta)
    {
        if (!Real) return;
        
        /*if (Input.IsActionJustPressed("dodge"))
        {
            _recording.Playback();
        }*/
        
        _ledgeVault.Process();
        _handleInteraction.Process(this);
    
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Real) return;
        
        _handleMovement.Process((float)delta);
        PushRigidbody.Process(this);
    }

    public static Player GetPlayerFromNode(Node anyNode)
    {
        return anyNode.GetTree().GetNodesInGroup("player").FirstOrDefault() as Player;
    }
}

public class HandleMovement
{
    [Export]
    public float Speed { get; set; } = 2000.0f * 0.25f;
    [Export]
    public float JumpSpeed { get; set; } = 1500.0f * 0.25f;
    [Export]
    public float Gravity { get; set; } = 50.0f * 0.25f;

    public Player _player;
    public BasicTimeoutProperty _jumpBuffer;
    public CoyoteTimeTimeout _coyoteTime;

    public Vector2 _calculatedVelocity = Vector2.Zero;

    public bool Disconnected = false;

    public HandleMovement(Player parent)
    {
        _player = parent;
        
        // Assuming TimeoutProperty and CoyoteTimeTimeout exist and are implemented.
        _jumpBuffer = new BasicTimeoutProperty(0.07f, _player);
        _coyoteTime = new CoyoteTimeTimeout(0.1f, _player); // todo fix
    }

    private void ApplyGravity(float delta)
    {
        _calculatedVelocity.Y += Gravity * delta * 120;
    }

    public void Process(float delta)
    {
        InputAndMovement(delta);
    }

    public void InputAndMovement(float delta)
    {
        // Assuming PlayerState exists and provides input direction.
        var direction = _player.PlayerAutoload.ProcessInputDirection(); 

        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBuffer.Activate();
        }

        if (_player.IsOnFloor())
        {
            Disconnected = false;
            _coyoteTime.Activate(CoyoteTimeTimeout.Surface.Floor);
        }
        else if (_player.IsOnWall()) // todo allow rope jump
        {
            _coyoteTime.Activate(CoyoteTimeTimeout.Surface.Wall);
        }

        // X input
        if (direction.X != 0)
        {
            var friction = (_player.IsOnFloor() || _player.IsOnWall()) ? 1.0f : 0.7f;
            var multiplicand = 1.0f;
            var weight = 0.7f;

            if (Input.IsActionPressed("crouch"))
            {
                multiplicand = 0.3f;
                weight = 0.75f;
            }

            var target = direction.X * Speed * multiplicand * 0.7f;
            
            // Assuming RandomUtil.SmoothLerpByDuration is implemented.
            _calculatedVelocity.X = PlayerUtil.SmoothLerpByDuration(_calculatedVelocity.X, target, 1.0f / (weight * friction), delta);
        }
        else // no x input
        {
            if (_player.IsOnFloor())
            {
                _calculatedVelocity.X = Mathf.Lerp(_calculatedVelocity.X, 0.0f, delta * 45);
            }
            else
            {
                _calculatedVelocity.X = Mathf.Lerp(_calculatedVelocity.X, 0.0f, delta * 6);
            }
        }

        bool onRope = _player.RopeClimb.GetOverlappingBodies().Any(node => true);
        bool snappedToWall = (_player.IsOnWall() || onRope) && _calculatedVelocity.Y >= -100;

        if (_player.IsOnCeiling())
        {
            _calculatedVelocity.Y = Math.Max(0, _calculatedVelocity.Y);
        }
        
        if (_player.IsOnFloor())
        {
            _calculatedVelocity.Y = 0;
        }
        else if (!snappedToWall)
        {
            ApplyGravity(delta);
        }
        
        Menu.INS.SetKeyAvailability("SPACE", _player.IsOnFloor() || _player.IsOnWall() || onRope);

        if (_coyoteTime.WasFloor() && _jumpBuffer.IsActive)
        {
            _calculatedVelocity.Y = -JumpSpeed;
            _jumpBuffer.Deactivate();
            _coyoteTime.Deactivate();
        }

        if (Input.IsActionJustReleased("jump"))
        {
            if (_calculatedVelocity.Y < 0)
            {
                _calculatedVelocity.Y *= 0.3f;
            }
        }

        if (snappedToWall)
        {
            bool climbable = onRope;
            
            if (!climbable)
            {
                for (int i = 0; i < _player.GetSlideCollisionCount(); i++)
                {
                    var collision = _player.GetSlideCollision(i);
                    if (collision.GetCollider() is ClimbableWall || collision.GetCollider() is CustomPhysicsBody)
                    {
                        climbable = true;
                        break;
                    }
                }
            }

            Menu.INS.SetKeyAvailability("SW", climbable);
            if (climbable)
            {
                _calculatedVelocity.Y = Mathf.Lerp(_calculatedVelocity.Y, direction.Y * JumpSpeed * 0.2f, delta * 60);
            }
            else
            {
                ApplyGravity(delta);
                _calculatedVelocity.Y = Mathf.Min(_calculatedVelocity.Y * 0.7f, 100);
            }
        }
        else
        {
            Menu.INS.SetKeyAvailability("SW", false);
        }
        

        if (_coyoteTime.WasWall() && _jumpBuffer.IsActive)
        {
            var newDir = (_player.GetWallNormal() + Vector2.Up) / 2.0f;
            _jumpBuffer.Deactivate();
            _coyoteTime.Deactivate();

            _calculatedVelocity.Y = newDir.Y * JumpSpeed;
            _calculatedVelocity.X = newDir.X * Speed * 1.2f;
        }

        _player.Velocity = _calculatedVelocity;
        _player.MoveAndSlide();
    }
}

public partial class LedgeVault : RefCounted
{
    public LedgeRaycast _rayIn;
    public LedgeRaycast _rayOut;
    public Node2D _rayGroup;

    public float _playerHeight = 120.0f * 0.25f;
    public float _playerWidth = 60.0f * 0.25f;

    public Player _player;

    public LedgeVault(Player parent)
    {
        _player = parent;
        // Assuming LedgeRaycast is a defined class for these nodes.
        _rayIn = parent.GetNode<LedgeRaycast>("Node/ledge-in");
        _rayOut = parent.GetNode<LedgeRaycast>("Node/ledge-out");
        _rayGroup = parent.GetNode<Node2D>("Node");
    }
    
    async void OnInteract(Player _)
    {
        await Animate(GoPoint());
    }

    public void Process()
    {
 
        
        // Assuming a global 'Signals' singleton for handling interaction.
        // The lambda is converted to an Action.
        if (IsAvailable())
        {
            var g = GoPoint();
            
            /*
            _player.PlayerAutoload.EmitSignal(
                nameof(_player.PlayerAutoload.Interaction), 
                g, 
                new Callable(this, nameof(OnInteract))
            );*/
            PlayerAutoload.EmitInteraction(g, OnInteract);;
        }

        var scale = _rayGroup.Scale;
        var inputDirX = _player.PlayerAutoload.InputDirection.X;
        scale.X = inputDirX != 0 ? inputDirX : scale.X;
        _rayGroup.Scale = scale;
    }

    private Vector2 GoPoint()
    {
        return (_rayIn.TargetPoint() + _rayOut.TargetPoint()) / 2.0f;
    }

    private bool IsAvailable()
    {
        return _rayIn.ValidDistance(_playerHeight) && _rayOut.ValidDistance(_playerHeight);
    }

    private async Task Animate(Vector2 target)
    {
        await VerticalAnim(target.Y);
        await HorizontalAnim(target.X);
    }

    private async Task VerticalAnim(float targetY)
    {
        float elapsed = 0.0f;
        float fromY = _player.GlobalPosition.Y;
        const float duration = 0.1f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            var pos = _player.GlobalPosition;
            pos.Y = Mathf.Lerp(fromY, targetY, t);
            _player.GlobalPosition = pos;
            elapsed += (float)_player.GetProcessDeltaTime();
            await _player.ToSignal(_player.GetTree(), "process_frame");
        }
        var finalPos = _player.GlobalPosition;
        finalPos.Y = targetY;
        _player.GlobalPosition = finalPos;
    }

    private async Task HorizontalAnim(float targetX)
    {
        float elapsed = 0.0f;
        float fromX = _player.GlobalPosition.X;
        const float duration = 0.1f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            var pos = _player.GlobalPosition;
            pos.X = Mathf.Lerp(fromX, targetX, t);
            _player.GlobalPosition = pos;
            elapsed += (float)_player.GetProcessDeltaTime();
            await _player.ToSignal(_player.GetTree(), "process_frame");
        }
        var finalPos = _player.GlobalPosition;
        finalPos.X = targetX;
        _player.GlobalPosition = finalPos;
    }
}

public static class PushRigidbody
{
    public static void Process(Player player)
    {
        for (int i = 0; i < player.GetSlideCollisionCount(); i++)
        {
            var collision = player.GetSlideCollision(i);
            Push(collision, player);
        }
    }
    private static void Push(KinematicCollision2D collision, Player p)
    {
        GodotObject col = collision.GetCollider();
        Vector2 normal = collision.GetNormal();
        if (col is RigidBody2D rigidBody)
        {
            rigidBody.ApplyCentralForce(normal * -500);
        }

        p.MaxSlides = 3;
        if (col is CustomPhysicsBody customPhysicsBody && p.IsOnFloor() && (normal.X > 0 == p.PlayerAutoload.InputDirection.X < 0))
        {
            customPhysicsBody.ApplyForce(normal * -10_000);
        }
        
    }
}


public class HandleInteraction
{
    public Player _player;
    public List<InteractableInfo> _interactables = new();
    public Sprite2D _sprite;
    private const float InteractCutoff = 100;
    
    //public void OnInteractable(Vector2 position, Action<Player> onInteract)
    public void OnInteractable(object? sender, InteractableInfo info)
    {
        //_interactables.Add(new InteractableInfo { Position = position, OnInteract = onInteract });
        _interactables.Add(info);
    }

    public HandleInteraction(Player playerParent)
    {
        _player = playerParent;
        _sprite = _player.GetNode<Sprite2D>("InteractIcon");
        Setup();
    }

    private void Setup()
    {
        // Assuming Signals is a singleton/autoload with an 'Interaction' signal
        //Signals.Interaction.Connect(new Callable(this, nameof(OnInteractable)));

       //_player.PlayerAutoload.Interaction += OnInteractable;
       PlayerAutoload.Interaction += OnInteractable;
    }

    public void Process(Player player)
    {
        if (_interactables.Count == 0)
        {
            ProcessSprite(false);
            return;
        }

        // Replicating the find_closest logic
        InteractableInfo? closestInteractable = null;
        float minDistanceSq = float.MaxValue;

        foreach (var info in _interactables)
        {
            float distSq = player.GlobalPosition.DistanceSquaredTo(info.Position);
            if (distSq < minDistanceSq)
            {
                minDistanceSq = distSq;
                closestInteractable = info;
            }
        }

        float closestDistance = Mathf.Sqrt(minDistanceSq);

        
        if (closestInteractable.HasValue && closestDistance < InteractCutoff)
        {
            ProcessSprite(true, closestInteractable.Value.Position);
            if (Input.IsActionJustPressed("interact"))
            {
                Interact(closestInteractable.Value.OnInteract);;
            }
        }
        else
        {
            ProcessSprite(false);
        }

        _interactables.Clear();
    }

    private Tween scaleTween;
    private bool targetDisplay = false;
    private Vector2 visibleScale = new Vector2(1, 1);
    private Vector2 invisibleScale = new Vector2(0, 0);

    private void ProcessSprite(bool display, Vector2? pos = null)
    {
        
        Menu.INS.SetKeyAvailability("E", display);
        //_sprite.Visible = display;

        if (targetDisplay != display)
        {
            targetDisplay = display;
            
            if (scaleTween != null && scaleTween.IsRunning())
                scaleTween.Kill();
            
            scaleTween = _player.GetTree().CreateTween();
            scaleTween.TweenProperty(_sprite, "scale", display ? visibleScale : invisibleScale, 0.2)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.Out);
        }
        
        _sprite.Visible = display || (scaleTween != null && scaleTween.IsRunning());
        
        
        if (display && pos.HasValue)
        {
            _sprite.GlobalPosition = pos.Value;
        }
    }

    private void Interact(Action<Player> onInteract)
    {
        onInteract(_player);
    }
}

public class PlayerUtil
{
    /// <summary>
    /// Calculates a single step of a framerate-independent smooth interpolation.
    /// </summary>
    public static float FormulaSmoothLerp(float current, float target, float speed, float delta)
    {
        // C# equivalent of: lerp(current, target, 1.0 - exp(-speed * delta))
        return Mathf.Lerp(current, target, 1.0f - (float)Math.Exp(-speed * delta));
    }
    
    /// <summary>
    /// Smoothly interpolates between a 'current' and 'target' value over a specified 'duration'.
    /// This is framerate-independent.
    /// </summary>
    /// <param name="current">The starting value.</param>
    /// <param name="target">The value to move towards.</param>
    /// <param name="duration">The time in seconds it should take to reach the target.</param>
    /// <param name="delta">The time since the last frame (e.g., GetProcessDeltaTime()).</param>
    /// <param name="percent">How close to the target to get in the given duration (0.0 to 1.0).</param>
    /// <returns>The interpolated value for the current frame.</returns>
    public static float SmoothLerpByDuration(float current, float target, float duration, float delta, float percent = 0.99f)
    {
        if (duration <= 0.0f)
        {
            return target; // Snap instantly if duration is zero or negative.
        }
    
        // Calculate the speed required to reach the 'percent' completion in the given 'duration'.
        var speed = -(float)Math.Log(1.0f - percent) / duration;
        
        return FormulaSmoothLerp(current, target, speed, delta);
    }
}