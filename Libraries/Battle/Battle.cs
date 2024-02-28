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
			var packedScene = GD.Load<PackedScene>("res://UI/FloatingNum/floating_num.tscn");
			var floatingNum = packedScene.Instantiate<FloatingNum>();
			floatingNum.SetText(value);
			body.AddChild(floatingNum);
		}
	}

	public enum EnemyState
	{
		Idle,
		Chase,
		Attack,
		Attacking,
		Died
	}

	public class EffectManager
	{
		private readonly PackedScene packedScene;
		public EffectManager(string name)
		{
			try
			{
				packedScene = GD.Load<PackedScene>($"res://Effect/{name}/{name}.tscn");
			}
			catch (Exception e)
			{
				GD.Print("Packed scene load error: " + e);
			}
		}
		public void Trigger(PhysicsBody2D body)
		{
			var effect = packedScene.Instantiate();
			body.AddChild(effect);
		}
	}
	public class SkillManager
	{
		private double cd = 0, tick = 0;
		private readonly PackedScene packedScene;
		public SkillManager(String name, double cd)
		{
			try
			{
				packedScene = GD.Load<PackedScene>($"res://Skill/{name}/{name}.tscn");
			}
			catch (Exception e)
			{
				GD.Print("Packed scene load error: " + e);
			}

			this.cd = cd;
			tick = cd;
		}
		public void ChangeCD(double value)
		{
			cd = value;
		}
		public void Trigger(Node2D body)
		{
			var skill = packedScene.Instantiate();
			body.AddChild(skill);

			tick = 0;
		}
		public void Tick(double delta)
		{
			tick += delta;
		}
		public bool Cooldown()
		{
			return tick >= cd;
		}
	}

}