using Godot;
using System;

namespace Battle
{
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
}