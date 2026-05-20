using System;

namespace PrototypeHomework
{
    public class LedWardrobe : Wardrobe, IMyCloneable<LedWardrobe>, ICloneable
    {
        public bool HasLedLighting { get; set; }
        public string SmartLed { get; set; } = string.Empty;

        public LedWardrobe()
        {
        }

        protected LedWardrobe(LedWardrobe other) : base(other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            HasLedLighting = other.HasLedLighting;
            SmartLed = other.SmartLed;
        }

        public override LedWardrobe Clone() => new LedWardrobe(this);

        LedWardrobe IMyCloneable<LedWardrobe>.Clone() => Clone();

        object ICloneable.Clone() => Clone();

        public override string GetInfo() =>
            $"{base.GetInfo()}, Подсветка LED: {(HasLedLighting ? "Да" : "Нет")}, Smart: {SmartLed}";
    }
}
