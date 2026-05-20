using System;
using Xunit;

namespace PrototypeHomework.Tests
{
    public class CloningTests
    {

        // 1. Cabinet — базовый класс иерархии

        [Fact]
        public void Cabinet_Clone_ReturnsNewInstance()
        {
            var original = MakeCabinet();
            Cabinet clone = original.Clone();

            Assert.NotNull(clone);
            Assert.NotSame(original, clone);
        }

        [Fact]
        public void Cabinet_Clone_CopiesToAllProperties()
        {
            var original = MakeCabinet();
            Cabinet clone = original.Clone();

            Assert.Equal(original.Id,           clone.Id);
            Assert.Equal(original.Name,         clone.Name);
            Assert.Equal(original.Manufacturer, clone.Manufacturer);
            Assert.Equal(original.Length,       clone.Length);
            Assert.Equal(original.Width,        clone.Width);
            Assert.Equal(original.Height,       clone.Height);
        }

        [Fact]
        public void Cabinet_Clone_MutationDoesNotAffectOriginal()
        {
            var original = MakeCabinet();
            Cabinet clone = original.Clone();

            clone.Id     = 999;
            clone.Name   = "Modified";
            clone.Length = 9999;

            Assert.Equal(1,         original.Id);
            Assert.Equal("Cabinet", original.Name);
            Assert.Equal(800,       original.Length);
        }

        [Fact]
        public void Cabinet_Clone_ReturnsCabinetType()
        {
            Cabinet clone = MakeCabinet().Clone();
            Assert.IsType<Cabinet>(clone);
        }

        // 2. Wardrobe — первый потомок

        [Fact]
        public void Wardrobe_Clone_ReturnsNewInstance()
        {
            var original = MakeWardrobe();
            Wardrobe clone = original.Clone();

            Assert.NotNull(clone);
            Assert.NotSame(original, clone);
        }

        [Fact]
        public void Wardrobe_Clone_CopiesToAllProperties()
        {
            var original = MakeWardrobe();
            Wardrobe clone = original.Clone();

            Assert.Equal(original.Id,            clone.Id);
            Assert.Equal(original.Name,          clone.Name);
            Assert.Equal(original.Manufacturer,  clone.Manufacturer);
            Assert.Equal(original.Length,        clone.Length);
            Assert.Equal(original.Width,         clone.Width);
            Assert.Equal(original.Height,        clone.Height);
            Assert.Equal(original.NumberOfDoors, clone.NumberOfDoors);
            Assert.Equal(original.HasMirror,     clone.HasMirror);
        }

        [Fact]
        public void Wardrobe_Clone_MutationDoesNotAffectOriginal()
        {
            var original = MakeWardrobe();
            Wardrobe clone = original.Clone();

            clone.HasMirror     = false;
            clone.NumberOfDoors = 1;

            Assert.True(original.HasMirror);
            Assert.Equal(3, original.NumberOfDoors);
        }

        [Fact]
        public void Wardrobe_Clone_ReturnsWardrobeType()
        {
            Wardrobe clone = MakeWardrobe().Clone();
            Assert.IsType<Wardrobe>(clone);
        }

        // 3. LedWardrobe — глубокий потомок

        [Fact]
        public void LedWardrobe_Clone_ReturnsNewInstance()
        {
            var original = MakeLedWardrobe();
            LedWardrobe clone = original.Clone();

            Assert.NotNull(clone);
            Assert.NotSame(original, clone);
        }

        [Fact]
        public void LedWardrobe_Clone_CopiesToAllProperties()
        {
            var original = MakeLedWardrobe();
            LedWardrobe clone = original.Clone();

            Assert.Equal(original.Id,             clone.Id);
            Assert.Equal(original.Name,           clone.Name);
            Assert.Equal(original.Manufacturer,   clone.Manufacturer);
            Assert.Equal(original.Length,         clone.Length);
            Assert.Equal(original.Width,          clone.Width);
            Assert.Equal(original.Height,         clone.Height);
            Assert.Equal(original.NumberOfDoors,  clone.NumberOfDoors);
            Assert.Equal(original.HasMirror,      clone.HasMirror);
            Assert.Equal(original.HasLedLighting, clone.HasLedLighting);
            Assert.Equal(original.SmartLed,       clone.SmartLed);
        }

        [Fact]
        public void LedWardrobe_Clone_MutationDoesNotAffectOriginal()
        {
            var original = MakeLedWardrobe();
            LedWardrobe clone = original.Clone();

            clone.SmartLed       = "Marusia Home";
            clone.HasLedLighting = false;

            Assert.Equal("Yandex Smart Home", original.SmartLed);
            Assert.True(original.HasLedLighting);
        }

        [Fact]
        public void LedWardrobe_Clone_ReturnsLedWardrobeType()
        {
            LedWardrobe clone = MakeLedWardrobe().Clone();
            Assert.IsType<LedWardrobe>(clone);
        }

        // 4. ICloneable — стандартный интерфейс

        [Fact]
        public void ICloneable_Cabinet_ReturnsCorrectTypeAndValues()
        {
            ICloneable original = MakeCabinet();

            object cloneObj = original.Clone();

            Assert.NotNull(cloneObj);
            Assert.IsType<Cabinet>(cloneObj);

            var clone = (Cabinet)cloneObj;
            Assert.NotSame(original, clone);
            Assert.Equal(((Cabinet)original).Id,   clone.Id);
            Assert.Equal(((Cabinet)original).Name, clone.Name);
        }

        [Fact]
        public void ICloneable_LedWardrobe_ReturnsCorrectTypeAndValues()
        {
            ICloneable original = MakeLedWardrobe();

            object cloneObj = original.Clone();

            Assert.IsType<LedWardrobe>(cloneObj);
            var clone = (LedWardrobe)cloneObj;
            Assert.Equal(((LedWardrobe)original).SmartLed, clone.SmartLed);
        }

        [Fact]
        public void ICloneable_Wardrobe_CastToWardrobeSucceeds()
        {
            ICloneable src = MakeWardrobe();
            var clone = Assert.IsType<Wardrobe>(src.Clone());
            Assert.NotSame(src, clone);
        }

        // 5. Ковариантность IMyCloneable<out T>

        [Fact]
        public void Covariance_LedWardrobeAssignableToFurnitureCloner()
        {
            IMyCloneable<LedWardrobe> ledCloner = MakeLedWardrobe();
            IMyCloneable<Furniture>   furnitureCloner = ledCloner; 
            Furniture clone = furnitureCloner.Clone();

            Assert.NotNull(clone);
            Assert.IsType<LedWardrobe>(clone);
        }

        [Fact]
        public void Covariance_ClonedObjectPreservesRealType()
        {
            IMyCloneable<Furniture> baseRef = MakeLedWardrobe();
            Furniture clone = baseRef.Clone();

            Assert.IsType<LedWardrobe>(clone);
            Assert.Equal(MakeLedWardrobe().SmartLed, ((LedWardrobe)clone).SmartLed);
        }

        [Fact]
        public void Covariance_WardrobeAssignableToCabinetCloner()
        {
            IMyCloneable<Wardrobe> wardrobeCloner = MakeWardrobe();
            IMyCloneable<Cabinet>  cabinetCloner  = wardrobeCloner;

            Cabinet clone = cabinetCloner.Clone();
            Assert.IsType<Wardrobe>(clone);
        }

        // 6. Типобезопасность: IMyCloneable<T> vs ICloneable

        [Fact]
        public void IMyCloneable_Cabinet_ReturnsTypedWithoutCast()
        {
            IMyCloneable<Cabinet> cloner = MakeCabinet();
            Cabinet clone = cloner.Clone();

            Assert.NotNull(clone);
            Assert.Equal(MakeCabinet().Id, clone.Id);
        }

        [Fact]
        public void IMyCloneable_LedWardrobe_ReturnsTypedWithoutCast()
        {
            IMyCloneable<LedWardrobe> cloner = MakeLedWardrobe();
            LedWardrobe clone = cloner.Clone();

            Assert.NotNull(clone);
            Assert.Equal("Yandex Smart Home", clone.SmartLed);
        }

        // Вспомогательные фабрики

        private static Cabinet MakeCabinet() => new Cabinet
        {
            Id           = 1,
            Name         = "Cabinet",
            Manufacturer = "Factory-A",
            Length       = 800,
            Width        = 400,
            Height       = 1800
        };

        private static Wardrobe MakeWardrobe() => new Wardrobe
        {
            Id            = 2,
            Name          = "Wardrobe",
            Manufacturer  = "Factory-B",
            Length        = 1200,
            Width         = 600,
            Height        = 2200,
            NumberOfDoors = 3,
            HasMirror     = true
        };

        private static LedWardrobe MakeLedWardrobe() => new LedWardrobe
        {
            Id             = 3,
            Name           = "LedWardrobe",
            Manufacturer   = "Factory-C",
            Length         = 1500,
            Width          = 650,
            Height         = 2400,
            NumberOfDoors  = 4,
            HasMirror      = false,
            HasLedLighting = true,
            SmartLed       = "Yandex Smart Home"
        };
    }
}
