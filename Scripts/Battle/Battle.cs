using Godot;
using System;

namespace Battle
{
	public interface IDamageable
	{
		public Ability Ability { get; }
		public Stats Stats { get; set; }
		public void TakeDamage(int damage);
	}
	public readonly struct Ability
	{
		public int Atk { get; }
		public int Def { get; }
		public int Hp { get; }

		public Ability(int atk, int def, int hp)
		{
			Atk = atk;
			Def = def;
			Hp = hp;
		}
		public Ability(Ability ability, double multiplier)
		{
			Atk = (int)(ability.Atk * multiplier);
			Def = (int)(ability.Def * multiplier);
			Hp = (int)(ability.Hp * multiplier);
		}
	}
	public class Stats
	{
		public int TotalAtk { get; private set; }
		public int TotalDef { get; private set; }
		public int TotalHp { get; private set; }
		public int CurrentHp { get; set; }

		// 構造函數中接收 Ability 对象
		public Stats(Ability ability)
		{
			TotalAtk = ability.Atk;
			TotalDef = ability.Def;
			TotalHp = ability.Hp;
			CurrentHp = TotalHp;
		}

		// 應用 Buff
		public void ApplyBuff(Ability buff)
		{
			TotalAtk += buff.Atk;
			TotalDef += buff.Def;
			TotalHp += buff.Hp;
		}

		// 應用 Debuff
		public void ApplyDebuff(Ability debuff)
		{
			TotalAtk -= debuff.Atk;
			TotalDef -= debuff.Def;
			TotalHp -= debuff.Hp;
		}
		public void ApplyHp(Node2D body, int heal)
		{
			if (CurrentHp + heal > TotalHp) return;

			CurrentHp += heal;

			DisplayNumber(body, heal);
		}
		public void LossHp(Node2D body, int damage)
		{
			damage = Math.Max(damage, 1);
			CurrentHp -= damage;

			DisplayNumber(body, -damage);
		}
		private static void DisplayNumber(Node2D body, int value)
		{
			var packedScene = GD.Load<PackedScene>("res://Scenes/UI/floating_num.tscn");
			var floatingNum = packedScene.Instantiate<FloatingNum>();
			floatingNum.SetText(value);
			body.AddChild(floatingNum);
		}
	}
}