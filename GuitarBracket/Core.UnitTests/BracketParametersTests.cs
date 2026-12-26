using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Core.UnitTests
{
    //TODO: XML комментарии не нужны, нужны атрибуты с названиями тестов для 
    // отображения в тест эксплорере
    /// <summary>
    /// Тесты класса <see cref="BracketParameters"/>.
    /// </summary>
    [TestFixture]
    public class BracketParametersTests
    {
        [TestCase(ParameterType.Length, 90.0, 110.0, 100.0)]
        [TestCase(ParameterType.Height, 50.0, 70.0, 60.0)]
        [TestCase(ParameterType.Width, 100.0, 120.0, 110.0)]
        [TestCase(ParameterType.SlotDepth, 70.0, 90.0, 80.0)]
        [TestCase(ParameterType.SlotWidth, 60.0, 80.0, 70.0)]
        public void Constructor_Default_SetsRangesAndInitialValues(
            ParameterType type,
            double min,
            double max,
            double initial)
        {
            var parameters = new BracketParameters();

            Parameter parameter = parameters.GetParameter(type);

            Assert.That(parameter.MinValue, Is.EqualTo(min));
            Assert.That(parameter.MaxValue, Is.EqualTo(max));
            Assert.That(parameter.Value, Is.EqualTo(initial));
        }

        [Test]
        public void Constants_HaveValuesFromSpecification()
        {
            Assert.That(BracketParameters.MinBackWallThickness, Is.EqualTo(20));
            Assert.That(BracketParameters.MinSideWallThickness, Is.EqualTo(20));
        }

        [Test]
        public void GetValue_Default_ReturnsInitialValue()
        {
            var parameters = new BracketParameters();

            Assert.That(parameters.GetValue(ParameterType.Length), Is.EqualTo(100));
        }

        [Test]
        public void SetValue_ValidValue_ChangesValue()
        {
            var parameters = new BracketParameters();

            parameters.SetValue(ParameterType.Height, 65);

            Assert.That(parameters.GetValue(ParameterType.Height), Is.EqualTo(65));
            Assert.That(parameters.GetParameter(ParameterType.Height).Value, Is.EqualTo(65));
        }

        [TestCase(ParameterType.Length, 89.0)]
        [TestCase(ParameterType.Length, 111.0)]
        [TestCase(ParameterType.Height, 49.0)]
        [TestCase(ParameterType.Width, 121.0)]
        [TestCase(ParameterType.SlotDepth, 69.0)]
        [TestCase(ParameterType.SlotWidth, 81.0)]
        public void SetValue_OutOfRange_ThrowsArgumentOutOfRangeException(
            ParameterType type,
            double value)
        {
            var parameters = new BracketParameters();
            double oldValue = parameters.GetValue(type);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => parameters.SetValue(type, value));
            Assert.That(parameters.GetValue(type), Is.EqualTo(oldValue));
        }

        [TestCase(ParameterType.Length, 90.0, true)]
        [TestCase(ParameterType.Length, 110.0, true)]
        [TestCase(ParameterType.Length, 89.9, false)]
        [TestCase(ParameterType.Height, 70.0, true)]
        [TestCase(ParameterType.Height, 70.1, false)]
        [TestCase(ParameterType.Width, 100.0, true)]
        [TestCase(ParameterType.Width, 99.9, false)]
        [TestCase(ParameterType.SlotDepth, 80.0, true)]
        [TestCase(ParameterType.SlotDepth, 90.1, false)]
        [TestCase(ParameterType.SlotWidth, 60.0, true)]
        [TestCase(ParameterType.SlotWidth, 59.9, false)]
        public void ValidationParameter_VariousValues_ReturnsExpected(
            ParameterType type,
            double value,
            bool expected)
        {
            var parameters = new BracketParameters();

            Assert.That(parameters.ValidationParameter(type, value), Is.EqualTo(expected));
        }

        [TestCase(100.0, 80.0, true)]
        [TestCase(100.0, 81.0, false)]
        [TestCase(90.0, 70.0, true)]
        [TestCase(90.0, 71.0, false)]
        [TestCase(110.0, 90.0, true)]
        public void IsSlotDepthDependencyValid_VariousValues_ReturnsExpected(
            double length,
            double slotDepth,
            bool expected)
        {
            var parameters = new BracketParameters();
            parameters.SetValue(ParameterType.Length, length);
            parameters.SetValue(ParameterType.SlotDepth, slotDepth);

            Assert.That(parameters.IsSlotDepthDependencyValid(), Is.EqualTo(expected));
        }

        [TestCase(110.0, 70.0, true)]
        [TestCase(110.0, 71.0, false)]
        [TestCase(100.0, 60.0, true)]
        [TestCase(100.0, 61.0, false)]
        [TestCase(120.0, 80.0, true)]
        public void IsSlotWidthDependencyValid_VariousValues_ReturnsExpected(
            double width,
            double slotWidth,
            bool expected)
        {
            var parameters = new BracketParameters();
            parameters.SetValue(ParameterType.Width, width);
            parameters.SetValue(ParameterType.SlotWidth, slotWidth);

            Assert.That(parameters.IsSlotWidthDependencyValid(), Is.EqualTo(expected));
        }
    }
}
