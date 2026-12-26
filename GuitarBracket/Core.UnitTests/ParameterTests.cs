using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Core.UnitTests
{
    //TODO
    /// <summary>
    /// Тесты класса <see cref="Parameter"/>.
    /// </summary>
    [TestFixture]
    public class ParameterTests
    {
        [Test]
        public void Constructor_ValidArguments_SetsMinMaxAndValue()
        {
            var parameter = new Parameter(10, 20, 15);

            Assert.That(parameter.MinValue, Is.EqualTo(10));
            Assert.That(parameter.MaxValue, Is.EqualTo(20));
            Assert.That(parameter.Value, Is.EqualTo(15));
        }

        [Test]
        public void Constructor_MinEqualsMax_CreatesParameter()
        {
            var parameter = new Parameter(10, 10, 10);

            Assert.That(parameter.Value, Is.EqualTo(10));
        }

        [Test]
        public void Constructor_MinGreaterThanMax_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new Parameter(20, 10, 15));
        }

        [TestCase(9.0)]
        [TestCase(20.5)]
        public void Constructor_InitialValueOutOfRange_ThrowsArgumentOutOfRangeException(
            double initialValue)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Parameter(10, 20, initialValue));
        }

        [TestCase(10.0)]
        [TestCase(15.0)]
        [TestCase(20.0)]
        public void Value_SetValueInRange_ChangesValue(double newValue)
        {
            var parameter = new Parameter(10, 20, 12);

            parameter.Value = newValue;

            Assert.That(parameter.Value, Is.EqualTo(newValue));
        }

        [TestCase(9.99)]
        [TestCase(20.01)]
        public void Value_SetValueOutOfRange_ThrowsAndKeepsOldValue(double newValue)
        {
            var parameter = new Parameter(10, 20, 12);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => parameter.Value = newValue);
            Assert.That(parameter.Value, Is.EqualTo(12));
        }

        [TestCase(10.0, true)]
        [TestCase(15.0, true)]
        [TestCase(20.0, true)]
        [TestCase(9.99, false)]
        [TestCase(20.01, false)]
        public void IsInRange_VariousValues_ReturnsExpected(double value, bool expected)
        {
            var parameter = new Parameter(10, 20, 15);

            Assert.That(parameter.IsInRange(value), Is.EqualTo(expected));
        }
    }
}
