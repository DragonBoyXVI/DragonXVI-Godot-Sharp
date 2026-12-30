using Godot;
using DragonXVI.Gamification.HealthSystem;

namespace DragonXVI.XVIGodot;

/// <summary>
/// GDScript compatible HealthUpdate object.
/// </summary>
[GlobalClass, Tool]
public partial class HealthUpdate : RefCounted
{
	HealthUpdate() {
		InternalHealthUpdate = new HealthUpdateEventArgs();
	}
	HealthUpdate( HealthUpdateEventArgs healthUpdate )
	{
		InternalHealthUpdate = healthUpdate;
	}
	
	private readonly HealthUpdateEventArgs InternalHealthUpdate;
	
	float PreviousHealth {
		set => InternalHealthUpdate.PreviousHealth = value;
		get => InternalHealthUpdate.PreviousHealth;
	}
	float CurrentHealth {
		set => InternalHealthUpdate.CurrentHealth = value;
		get => InternalHealthUpdate.CurrentHealth;
	}
	float MaxHealth {
		set => InternalHealthUpdate.MaxHealth = value;
		get => InternalHealthUpdate.MaxHealth;
	}
	
	bool IsHeal() => InternalHealthUpdate.IsHeal;
	bool IsDamage() => InternalHealthUpdate.IsDamage;
	
	float GetCurrentHealthPercentage() => InternalHealthUpdate.CurrentHealthPercentage;
	
	bool IsFatal() => InternalHealthUpdate.IsFatal;
	bool IsRevive() => InternalHealthUpdate.IsRevive;
}