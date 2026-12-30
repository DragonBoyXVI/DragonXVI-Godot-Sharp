using DragonXVI.Gamification.HealthSystem;
using Godot;

namespace DragonXVI.XVIGodot;

/// <summary>
/// Generic health component.
/// Holds a health value and emits updates when it changes.
/// </summary>
[GlobalClass, Tool]
public partial class HealthNode : Node
{
	[Signal]
	public delegate void HealthChangedEventHandler( HealthUpdate healthUpdate );
	
	public HealthNode()
	{
		InternalHealth = new();
	}
	public HealthNode( HealthComponent health )
	{
		InternalHealth = health;
	}
	
	private readonly HealthComponent InternalHealth;
	
	/// <summary>
	/// If true, health can go below zero.
	/// </summary>
	[Export]
	private bool NegativesAllowed
	{
		set => InternalHealth.NegativesAllowed = value;
		get => InternalHealth.NegativesAllowed;
	}
	
	/// <summary>
	/// The max health this can have.
	/// </summary>
	[Export]
	public float MaxHealth
	{
		set => InternalHealth.SetMaxHealth( value );
		get => InternalHealth.GetMaxHealth();
	}
	/// <summary>
	/// The current health of this.
	/// Gets set to max health on ready.
	/// </summary>
	public float CurrentHealth
	{
		set => InternalHealth.SetHealth( value );
		get => InternalHealth.GetHealth();
	}

	public override void _Ready()
	{
		if ( Engine.IsEditorHint() )
		{
			XVIFuncs.SetNodeProcesses( this, false );
			return;
		}
		CurrentHealth = MaxHealth;
	}
	public override void _EnterTree()
	{
		if ( Engine.IsEditorHint() ) return;
		InternalHealth.OnHealthChanged += OnInternalHealthUpdate;
	}
	public override void _ExitTree()
	{
		if ( Engine.IsEditorHint() ) return;
		InternalHealth.OnHealthChanged -= OnInternalHealthUpdate;
	}
	
	public void Damage(float damageAmount) => CurrentHealth -= damageAmount;
	public void Heal( float healAmount ) => CurrentHealth += healAmount;
	public float GetCurrentHealthPercentage() => InternalHealth.GetHealthPercent();
	
	private void OnInternalHealthUpdate(object? sender, HealthUpdateEventArgs e)
	{
		EmitSignal( SignalName.HealthChanged, new HealthUpdate( e ) );
	}
}