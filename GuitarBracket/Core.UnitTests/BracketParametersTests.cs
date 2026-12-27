using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Core.UnitTests
{

    [TestFixture(Description = "Тесты класса BracketParameters")]

    //TODO: XML комментарии не нужны, нужны атрибуты с названиями тестов для 
    // отображения в тест эксплорере
    /// <summary>
    /// Тесты класса <see cref="BracketParameters"/>.
    /// </summary>
    [TestFixture]

    public class BracketParametersTests
    {
        [TestCase(
            ParameterType.Length, 90.0, 110.0, 100.0,
            TestName = "Конструктор: длина L — диапазон 90–110, начальное 100")]
        [TestCase(
            ParameterType.Height, 50.0, 70.0, 60.0,
            TestName = "Конструктор: высота H — диапазон 50–70, начальное 60")]
        [TestCase(
            ParameterType.Width, 100.0, 120.0, 110.0,
            TestName = "Конструктор: ширина B — диапазон 100–120, начальное 110")]
        [TestCase(
            ParameterType.SlotDepth, 70.0, 90.0, 80.0,
            TestName = "Конструктор: глубина паза l1 — диапазон 70–90, начальное 80")]
        [TestCase(
            ParameterType.SlotWidth, 60.0, 80.0, 70.0,
            TestName = "Конструктор: ширина паза b1 — диапазон 60–80, начальное 70")]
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

        [Test(Description = "Константы минимальной толщины стенок равны 20 мм по ТЗ")]
        public void Constants_HaveValuesFromSpecification()
        {
            Assert.That(BracketParameters.MinBackWallThickness, Is.EqualTo(20));
            Assert.That(BracketParameters.MinSideWallThickness, Is.EqualTo(20));
        }

        [Test(Description = "GetValue возвращает начальное значение длины (100)")]
        public void GetValue_Default_ReturnsInitialValue()
        {
            var parameters = new BracketParameters();

            Assert.That(parameters.GetValue(ParameterType.Length), Is.EqualTo(100));
        }

        [Test(Description = "SetValue с допустимым значением меняет значение параметра")]
        public void SetValue_ValidValue_ChangesValue()
        {
            var parameters = new BracketParameters();

            parameters.SetValue(ParameterType.Height, 65);

            Assert.That(parameters.GetValue(ParameterType.Height), Is.EqualTo(65));
            Assert.That(parameters.GetParameter(ParameterType.Height).Value, Is.EqualTo(65));
        }

        [TestCase(
            ParameterType.Length, 89.0,
            TestName = "SetValue: длина 89 меньше минимума — исключение")]
        [TestCase(
            ParameterType.Length, 111.0,
            TestName = "SetValue: длина 111 больше максимума — исключение")]
        [TestCase(
            ParameterType.Height, 49.0,
            TestName = "SetValue: высота 49 меньше минимума — исключение")]
        [TestCase(
            ParameterType.Width, 121.0,
            TestName = "SetValue: ширина 121 больше максимума — исключение")]
        [TestCase(
            ParameterType.SlotDepth, 69.0,
            TestName = "SetValue: глубина паза 69 меньше минимума — исключение")]
        [TestCase(
            ParameterType.SlotWidth, 81.0,
            TestName = "SetValue: ширина паза 81 больше максимума — исключение")]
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

        [TestCase(
            ParameterType.Length, 90.0, true,
            TestName = "ValidationParameter: длина 90 (нижняя граница) — допустима")]
        [TestCase(
            ParameterType.Length, 110.0, true,
            TestName = "ValidationParameter: длина 110 (верхняя граница) — допустима")]
        [TestCase(
            ParameterType.Length, 89.9, false,
            TestName = "ValidationParameter: длина 89,9 — недопустима")]
        [TestCase(
            ParameterType.Height, 70.0, true,
            TestName = "ValidationParameter: высота 70 (верхняя граница) — допустима")]
        [TestCase(
            ParameterType.Height, 70.1, false,
            TestName = "ValidationParameter: высота 70,1 — недопустима")]
        [TestCase(
            ParameterType.Width, 100.0, true,
            TestName = "ValidationParameter: ширина 100 (нижняя граница) — допустима")]
        [TestCase(
            ParameterType.Width, 99.9, false,
            TestName = "ValidationParameter: ширина 99,9 — недопустима")]
        [TestCase(
            ParameterType.SlotDepth, 80.0, true,
            TestName = "ValidationParameter: глубина паза 80 — допустима")]
        [TestCase(
            ParameterType.SlotDepth, 90.1, false,
            TestName = "ValidationParameter: глубина паза 90,1 — недопустима")]
        [TestCase(
            ParameterType.SlotWidth, 60.0, true,
            TestName = "ValidationParameter: ширина паза 60 (нижняя граница) — допустима")]
        [TestCase(
            ParameterType.SlotWidth, 59.9, false,
            TestName = "ValidationParameter: ширина паза 59,9 — недопустима")]
        public void ValidationParameter_VariousValues_ReturnsExpected(
            ParameterType type,
            double value,
            bool expected)
        {
            var parameters = new BracketParameters();

            Assert.That(parameters.ValidationParameter(type, value), Is.EqualTo(expected));
        }

        [TestCase(
            100.0, 80.0, true,
            TestName = "Зависимость l1 от L: L=100, l1=80 — стенка 20 мм, корректно")]
        [TestCase(
            100.0, 81.0, false,
            TestName = "Зависимость l1 от L: L=100, l1=81 — стенка меньше 20 мм, ошибка")]
        [TestCase(
            90.0, 70.0, true,
            TestName = "Зависимость l1 от L: L=90, l1=70 — стенка 20 мм, корректно")]
        [TestCase(
            90.0, 71.0, false,
            TestName = "Зависимость l1 от L: L=90, l1=71 — стенка меньше 20 мм, ошибка")]
        [TestCase(
            110.0, 90.0, true,
            TestName = "Зависимость l1 от L: L=110, l1=90 — стенка 20 мм, корректно")]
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

        [TestCase(
            110.0, 70.0, true,
            TestName = "Зависимость b1 от B: B=110, b1=70 — стенки по 20 мм, корректно")]
        [TestCase(
            110.0, 71.0, false,
            TestName = "Зависимость b1 от B: B=110, b1=71 — стенки меньше 20 мм, ошибка")]
        [TestCase(
            100.0, 60.0, true,
            TestName = "Зависимость b1 от B: B=100, b1=60 — стенки по 20 мм, корректно")]
        [TestCase(
            100.0, 61.0, false,
            TestName = "Зависимость b1 от B: B=100, b1=61 — стенки меньше 20 мм, ошибка")]
        [TestCase(
            120.0, 80.0, true,
            TestName = "Зависимость b1 от B: B=120, b1=80 — стенки по 20 мм, корректно")]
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
