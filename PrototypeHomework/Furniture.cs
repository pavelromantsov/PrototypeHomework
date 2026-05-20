using System;

namespace PrototypeHomework
{
    public abstract class Furniture:IMyCloneable <Furniture>, ICloneable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;

        protected Furniture()
        {
        }

        protected Furniture(Furniture other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Id = other.Id;
            Name = other.Name;
            Manufacturer = other.Manufacturer;
        }

        public abstract Furniture Clone();

        Furniture IMyCloneable<Furniture>.Clone() => Clone();

        object ICloneable.Clone() => Clone();

        public virtual string GetInfo() => $"[ID:{Id}] {Name}, Производитель: {Manufacturer}";
    }
}
