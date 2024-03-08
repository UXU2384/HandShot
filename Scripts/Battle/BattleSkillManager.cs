using Godot;
using System;

namespace Battle
{
    public class SkillManager
    {
        private double cd = 0, tick = 0;
        private readonly PackedScene packedScene;
        public SkillManager(string name, double cd)
        {
            try
            {
                packedScene = GD.Load<PackedScene>($"res://Scenes/Skill/{name}.tscn");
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