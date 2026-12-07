using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class PoisonBladeConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("max_stacks")]
	public int MaxStacks { get; set; } = 4;

	[JsonPropertyName("tick_damage")]
	public int TickDamage { get; set; } = 2;

	[JsonPropertyName("tick_interval")]
	public float TickInterval { get; set; } = 1f;

	[JsonPropertyName("burst_damage")]
	public int BurstDamage { get; set; } = 8;

	[JsonPropertyName("burst_cooldown")]
	public float BurstCooldown { get; set; } = 3f;

	[JsonPropertyName("combat_timeout")]
	public float CombatTimeout { get; set; } = 4f;
}
