using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Core.UnitTests
{

    [TestFixture(Description = "Тесты класса BracketParameters")]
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
        [TestCase(
            ParameterType.OuterFilletRadius, 2.0, 10.0, 5.0,
            TestName = "Конструктор: радиус внешних углов R1 — диапазон 2–10, начальное 5")]
        [TestCase(
            ParameterType.SlotFilletRadius, 2.0, 10.0, 5.0,
            TestName = "Конструктор: радиус углов паза R2 — диапазон 2–10, начальное 5")]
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
        [TestCase(
            ParameterType.OuterFilletRadius, 1.9,
            TestName = "SetValue: радиус R1 1,9 меньше минимума — исключение")]
        [TestCase(
            ParameterType.OuterFilletRadius, 10.1,
            TestName = "SetValue: радиус R1 10,1 больше максимума — исключение")]
        [TestCase(
            ParameterType.SlotFilletRadius, 1.9,
            TestName = "SetValue: радиус R2 1,9 меньше минимума — исключение")]
        [TestCase(
            ParameterType.SlotFilletRadius, 10.1,
            TestName = "SetValue: радиус R2 10,1 больше максимума — исключение")]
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
        [TestCase(
            ParameterType.OuterFilletRadius, 2.0, true,
            TestName = "ValidationParameter: радиус R1 2 (нижняя граница) — допустим")]
        [TestCase(
            ParameterType.OuterFilletRadius, 10.0, true,
            TestName = "ValidationParameter: радиус R1 10 (верхняя граница) — допустим")]
        [TestCase(
            ParameterType.OuterFilletRadius, 10.01, false,
            TestName = "ValidationParameter: радиус R1 10,01 — недопустим")]
        [TestCase(
            ParameterType.SlotFilletRadius, 1.99, false,
            TestName = "ValidationParameter: радиус R2 1,99 — недопустим")]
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


        [TestCase(
    ParameterType.OuterFilletRadius, 2.0,
    TestName = "SetValue: радиус R1 2 (минимум) — принимается")]
        [TestCase(
    ParameterType.OuterFilletRadius, 10.0,
    TestName = "SetValue: радиус R1 10 (максимум) — принимается")]
        [TestCase(
    ParameterType.SlotFilletRadius, 2.0,
    TestName = "SetValue: радиус R2 2 (минимум) — принимается")]
        [TestCase(
    ParameterType.SlotFilletRadius, 10.0,
    TestName = "SetValue: радиус R2 10 (максимум) — принимается")]
        public void SetValue_FilletRadiusInRange_ChangesValue(
    ParameterType type,
    double value)
        {
            var parameters = new BracketParameters();

            parameters.SetValue(type, value);

            Assert.That(parameters.GetValue(type), Is.EqualTo(value));
        }

        [Test(Description = "По умолчанию оба скругления выключены")]
        public void Constructor_Default_FilletsAreDisabled()
        {
            var parameters = new BracketParameters();

            Assert.That(parameters.IsOuterFilletEnabled, Is.False);
            Assert.That(parameters.IsSlotFilletEnabled, Is.False);
        }

        [Test(Description = "Флажки скруглений включаются, выключаются и не зависят друг от друга")]
        public void FilletFlags_SetAndReset_AreIndependent()
        {
            var parameters = new BracketParameters();

            parameters.IsOuterFilletEnabled = true;
            Assert.That(parameters.IsOuterFilletEnabled, Is.True);
            Assert.That(parameters.IsSlotFilletEnabled, Is.False);

            parameters.IsSlotFilletEnabled = true;
            parameters.IsOuterFilletEnabled = false;
            Assert.That(parameters.IsOuterFilletEnabled, Is.False);
            Assert.That(parameters.IsSlotFilletEnabled, Is.True);
        }

        [Test(Description = "Константы скруглений имеют ожидаемые значения")]
        public void Constants_FilletValues_AreExpected()
        {
            Assert.That(BracketParameters.MinFilletRadius, Is.EqualTo(2));
            Assert.That(BracketParameters.MaxFilletRadius, Is.EqualTo(10));
            Assert.That(BracketParameters.DefaultFilletRadius, Is.EqualTo(5));
        }

        [Test(Description = "Максимальный радиус меньше минимальной толщины стенок")]
        public void Constants_MaxFilletRadius_LessThanMinWallThickness()
        {
            Assert.That(
                BracketParameters.MaxFilletRadius,
                Is.LessThan(BracketParameters.MinSideWallThickness));
            Assert.That(
                BracketParameters.MaxFilletRadius,
                Is.LessThan(BracketParameters.MinBackWallThickness));
        }

        [Test(Description = "Диапазон радиуса не зависит от остальных параметров")]
        public void FilletRadiusRange_OtherParametersChanged_RangeNotChanged()
        {
            var parameters = new BracketParameters();

            parameters.SetValue(ParameterType.Length, 90);
            parameters.SetValue(ParameterType.SlotDepth, 70);
            parameters.SetValue(ParameterType.Width, 100);
            parameters.SetValue(ParameterType.SlotWidth, 60);

            Parameter outer = parameters.GetParameter(ParameterType.OuterFilletRadius);
            Parameter slot = parameters.GetParameter(ParameterType.SlotFilletRadius);
            Assert.That(outer.MinValue, Is.EqualTo(2));
            Assert.That(outer.MaxValue, Is.EqualTo(10));
            Assert.That(slot.MinValue, Is.EqualTo(2));
            Assert.That(slot.MaxValue, Is.EqualTo(10));
        }

        [Test(Description = "Максимальные радиусы не нарушают проверку зависимостей паза")]
        public void Dependencies_MaxFilletRadius_DoNotAffectSlotChecks()
        {
            var parameters = new BracketParameters();
            parameters.SetValue(ParameterType.OuterFilletRadius, 10);
            parameters.SetValue(ParameterType.SlotFilletRadius, 10);

            Assert.That(parameters.IsSlotDepthDependencyValid(), Is.True);
            Assert.That(parameters.IsSlotWidthDependencyValid(), Is.True);
        }

        [Test(Description = "Тексты ошибок совпадают с формулировками из ТЗ")]
        public void ErrorMessages_MatchSpecification()
        {
            Assert.That(
                BracketParameters.SlotDepthErrorMessage,
                Is.EqualTo(
                    "Глубина паза слишком велика для заданной длины кронштейна "
                    + "(минимальная толщина стенки — 20 мм)"));
            Assert.That(
                BracketParameters.SlotWidthErrorMessage,
                Is.EqualTo(
                    "Ширина паза слишком велика для заданной ширины кронштейна "
                    + "(минимальная толщина каждой боковой стенки — 20 мм)"));
        }
    }
}
