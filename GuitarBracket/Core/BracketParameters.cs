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
