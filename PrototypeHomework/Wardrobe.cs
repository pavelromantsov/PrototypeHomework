using System;

namespace PrototypeHomework
{

    public class Wardrobe : Cabinet, IMyCloneable<Wardrobe>, ICloneable
    {
        public int NumberOfDoors { get; set; }
        public bool HasMirror { get; set; }

        public Wardrobe()
        {
        }
        public Wardrobe(Wardrobe other) : base(other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            NumberOfDoors = other.NumberOfDoors;
            HasMirror = other.HasMirror;
        }

        public override Wardrobe Clone() => new Wardrobe(this);

        Wardrobe IMyCloneable<Wardrobe>.Clone() => Clone();

        object ICloneable.Clone() => Clone();

        public override string GetInfo() => 
            $"{base.GetInfo()}, Дверей: {NumberOfDoors}, Зеркало: {(HasMirror ? "Есть" : "Нет")}";
    }
}
