using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Core.UnitTests
{
    [TestFixture(Description = "Тесты класса Parameter")]
    //TODO
    /// <summary>
    /// Тесты класса <see cref="Parameter"/>.
    /// </summary>
    [TestFixture]
    public class ParameterTests
    {
        [TestCase(TestName = "Конструктор: корректные аргументы задают границы и значение")]
        public void Constructor_ValidArguments_SetsMinMaxAndValue()
        {
            var parameter = new Parameter(10, 20, 15);

            Assert.That(parameter.MinValue, Is.EqualTo(10));
            Assert.That(parameter.MaxValue, Is.EqualTo(20));
            Assert.That(parameter.Value, Is.EqualTo(15));
        }

        [TestCase(TestName = "Конструктор: минимум равен максимуму — параметр создаётся")]
        public void Constructor_MinEqualsMax_CreatesParameter()
        {
            var parameter = new Parameter(10, 10, 10);

            Assert.That(parameter.Value, Is.EqualTo(10));
        }

        [TestCase(TestName = "Конструктор: минимум больше максимума — ArgumentException")]
        public void Constructor_MinGreaterThanMax_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new Parameter(20, 10, 15));
        }

        [TestCase(
            9.0,
            TestName = "Конструктор: начальное значение 9 меньше минимума — исключение")]
        [TestCase(
            20.5,
            TestName = "Конструктор: начальное значение 20,5 больше максимума — исключение")]
        public void Constructor_InitialValueOutOfRange_ThrowsArgumentOutOfRangeException(
            double initialValue)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Parameter(10, 20, initialValue));
        }

        [TestCase(
            10.0,
            TestName = "Value: установка нижней границы (10) — значение меняется")]
        [TestCase(
            15.0,
            TestName = "Value: установка середины диапазона (15) — значение меняется")]
        [TestCase(
            20.0,
            TestName = "Value: установка верхней границы (20) — значение меняется")]
        public void Value_SetValueInRange_ChangesValue(double newValue)
        {
            var parameter = new Parameter(10, 20, 12);

            parameter.Value = newValue;

            Assert.That(parameter.Value, Is.EqualTo(newValue));
        }

        [TestCase(
            9.99,
            TestName = "Value: установка 9,99 ниже минимума — исключение, значение прежнее")]
        [TestCase(
            20.01,
            TestName = "Value: установка 20,01 выше максимума — исключение, значение прежнее")]
        public void Value_SetValueOutOfRange_ThrowsAndKeepsOldValue(double newValue)
        {
            var parameter = new Parameter(10, 20, 12);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => parameter.Value = newValue);
            Assert.That(parameter.Value, Is.EqualTo(12));
        }

        [TestCase(
            10.0, true,
            TestName = "IsInRange: 10 (нижняя граница) — входит в диапазон")]
        [TestCase(
            15.0, true,
            TestName = "IsInRange: 15 (середина) — входит в диапазон")]
        [TestCase(
            20.0, true,
            TestName = "IsInRange: 20 (верхняя граница) — входит в диапазон")]
        [TestCase(
            9.99, false,
            TestName = "IsInRange: 9,99 — не входит в диапазон")]
        [TestCase(
            20.01, false,
            TestName = "IsInRange: 20,01 — не входит в диапазон")]
        public void IsInRange_VariousValues_ReturnsExpected(double value, bool expected)
        {
            var parameter = new Parameter(10, 20, 15);

            Assert.That(parameter.IsInRange(value), Is.EqualTo(expected));
        }
    }
}
