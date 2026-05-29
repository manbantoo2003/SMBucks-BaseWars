namespace Sandbox;

public enum DamageType
{
	Raid,
	Bullet,
	Explosive
}

public struct CombatDamageInfo
{
	public float Amount;
	public DamageType Type;
	public Guid AttackerId;
}

public interface IDamageable
{
	void TakeDamage( CombatDamageInfo info );
}
