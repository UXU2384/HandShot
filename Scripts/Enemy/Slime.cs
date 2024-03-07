using Godot;
using System;
using Battle;
public partial class Slime : Enemy
{
    public override void _Ready()
    {
		BasicAbility = new Ability(10, 0, 20);
		magnification = 1.2;
		exp = 10;
        base._Ready();
    }
}
