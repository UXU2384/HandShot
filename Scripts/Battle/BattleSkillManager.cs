using Godot;

namespace Battle
{
    public interface ISkill
    {
        string SkillName { get; }
        string SkillDescription { get; }
        int Level { get; set; }
        void Selected(int fingerNum);
    }

    public interface IBullet
    {
        double Magnification { get; set; }
    }

    public class BulletManager
    {
        readonly PackedScene bullet;
        public BulletManager(PackedScene packedScene)
        {
            bullet = packedScene;
        }
        public void Trigger(Node body, double magnification)
        {
            var weaponInstance = bullet.Instantiate();

            if (weaponInstance is IBullet bulletInstance)
            {
                bulletInstance.Magnification = magnification;
                body.AddChild(weaponInstance);
            }
        }
    }
}