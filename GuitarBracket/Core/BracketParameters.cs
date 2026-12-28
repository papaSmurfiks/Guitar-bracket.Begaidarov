using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    /// <summary>
    /// Набор изменяемых параметров кронштейна.
    /// </summary>
    public class BracketParameters
    {
        /// <summary>
        /// Минимальная толщина задней стенки, мм.
        /// </summary>
        public const double MinBackWallThickness = 20;

        /// <summary>
        /// Минимальная толщина каждой боковой стенки, мм.
        /// </summary>
        public const double MinSideWallThickness = 20;

        private readonly Dictionary<ParameterType, Parameter> _parametersDictionary;

        /// <summary>
        /// Минимальный радиус скругления, мм.
        /// </summary>
        public const double MinFilletRadius = 2;

        /// <summary>
        /// Максимальный радиус скругления, мм. Равен отступу h1, чтобы скругление
        /// верхнего угла стенки не задевало крепёжные отверстия.
        /// </summary>
        public const double MaxFilletRadius = 10;

        /// <summary>
        /// Радиус скругления по умолчанию, мм.
        /// </summary>
        public const double DefaultFilletRadius = 5;

        /// <summary>
        /// Сообщение об ошибке зависимости l1 и L (формулировка из ТЗ).
        /// </summary>
        public const string SlotDepthErrorMessage =
            "Глубина паза слишком велика для заданной длины кронштейна "
            + "(минимальная толщина стенки — 20 мм)";

        /// <summary>
        /// Сообщение об ошибке зависимости b1 и B (формулировка из ТЗ).
        /// </summary>
        public const string SlotWidthErrorMessage =
            "Ширина паза слишком велика для заданной ширины кронштейна "
            + "(минимальная толщина каждой боковой стенки — 20 мм)";

        /// <summary>
        /// Скруглять ли внешние углы.
        /// </summary>
        public bool IsOuterFilletEnabled { get; set; }

        /// <summary>
        /// Скруглять ли углы дна паза.
        /// </summary>
        public bool IsSlotFilletEnabled { get; set; }

        /// <summary>
        /// Создаёт параметры с диапазонами и значениями по умолчанию.
        /// </summary>
        public BracketParameters()
        {
            _parametersDictionary = new Dictionary<ParameterType, Parameter>
            {
                { ParameterType.Length, new Parameter(90, 110, 100) },
                { ParameterType.Height, new Parameter(50, 70, 60) },
                { ParameterType.Width, new Parameter(100, 120, 110) },
                { ParameterType.SlotDepth, new Parameter(70, 90, 80) },
                { ParameterType.SlotWidth, new Parameter(60, 80, 70) },
                { ParameterType.OuterFilletRadius, 
                    new Parameter(MinFilletRadius, MaxFilletRadius, DefaultFilletRadius) },
                { ParameterType.SlotFilletRadius,
                    new Parameter(MinFilletRadius, MaxFilletRadius, DefaultFilletRadius) },
            };
        }

        /// <summary>
        /// Возвращает объект параметра.
        /// </summary>
        /// <param name="parameterType">Тип параметра.</param>
        /// <returns>Параметр.</returns>
        public Parameter GetParameter(ParameterType parameterType)
        {
            return _parametersDictionary[parameterType];
        }

        /// <summary>
        /// Возвращает значение параметра.
        /// </summary>
        /// <param name="parameterType">Тип параметра.</param>
        /// <returns>Значение параметра.</returns>
        public double GetValue(ParameterType parameterType)
        {
            return _parametersDictionary[parameterType].Value;
        }

        /// <summary>
        /// Записывает значение параметра.
        /// </summary>
        /// <param name="parameterType">Тип параметра.</param>
        /// <param name="value">Новое значение.</param>
        public void SetValue(ParameterType parameterType, double value)
        {
            _parametersDictionary[parameterType].Value = value;
        }

        /// <summary>
        /// Проверяет, входит ли значение в диапазон параметра.
        /// </summary>
        /// <param name="parameterType">Тип параметра.</param>
        /// <param name="value">Проверяемое значение.</param>
        /// <returns>True, если значение допустимо.</returns>
        public bool ValidationParameter(ParameterType parameterType, double value)
        {
            return _parametersDictionary[parameterType].IsInRange(value);
        }

        /// <summary>
        /// Проверяет условие l1 ≤ L − 20.
        /// </summary>
        /// <returns>True, если условие выполнено.</returns>
        public bool IsSlotDepthDependencyValid()
        {
            return GetValue(ParameterType.SlotDepth)
                <= GetValue(ParameterType.Length) - MinBackWallThickness;
        }

        /// <summary>
        /// Проверяет условие b1 ≤ B − 40.
        /// </summary>
        /// <returns>True, если условие выполнено.</returns>
        public bool IsSlotWidthDependencyValid()
        {
            return GetValue(ParameterType.SlotWidth)
                <= GetValue(ParameterType.Width) - 2 * MinSideWallThickness;
        }
    }
}
