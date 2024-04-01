using Godot;
using Battle;
public partial class Player : CharacterBody2D, IDamageable
{
	static Player instance;
	public Sprite2D[] sprites;

	public static Player Instance
	{
		get { return instance; }
	}
	public override void _Ready()
	{
		instance?.QueueFree();
		instance = this;

		Ability = new Ability(BasicAbility, 1);
		Stats = new Stats(Ability);
		exp = 0;

		GetGameWindowSize();
		CreateFingerSprite();

		PackedScene waterGun = GD.Load<PackedScene>("res://Scenes/Skill/water_gun.tscn");
		PackedScene shield = GD.Load<PackedScene>("res://Scenes/Skill/slime_shield.tscn");

		Skills = new string[5];
		for (int i = 0; i < 4; i++)
		{
			SetSkill(i, waterGun.Instantiate());
		}
		var shieldInstance = shield.Instantiate() as SlimeShield;
		SetSkill(4, shieldInstance);
		shieldInstance.Selected(4);
	}
	public override void _PhysicsProcess(double delta)
	{
		UpdateFingerPositions(calculator.fingerPosition);
	}
}
