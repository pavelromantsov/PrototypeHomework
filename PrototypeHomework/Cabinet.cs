using System;

namespace PrototypeHomework
{

    public class Cabinet : Furniture, IMyCloneable<Cabinet>, ICloneable
    {
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public Cabinet()
        {
        }

        protected Cabinet(Cabinet other) : base(other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Length = other.Length;
            Width = other.Width;
            Height = other.Height;
        }

        public override Cabinet Clone() => new Cabinet(this);

        Cabinet IMyCloneable<Cabinet>.Clone() => Clone();

        object ICloneable.Clone() => Clone();

        public override string GetInfo() => 
            $"{base.GetInfo()}, Размеры: {Length}x{Width}x{Height} мм";
    }
}
