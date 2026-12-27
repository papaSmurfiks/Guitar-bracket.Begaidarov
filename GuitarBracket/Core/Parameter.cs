using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    /// <summary>
    /// Числовой параметр с допустимым диапазоном значений.
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// Текущее значение параметра.
        /// </summary>
        //TODO: XML-comments
        private double _value;

        /// <summary>
        /// Создаёт параметр.
        /// </summary>
        /// <param name="minValue">Минимальное значение.</param>
        /// <param name="maxValue">Максимальное значение.</param>
        /// <param name="initialValue">Начальное значение.</param>
        public Parameter(double minValue, double maxValue, double initialValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentException(
                    "Минимальное значение больше максимального.");
            }

            MinValue = minValue;
            MaxValue = maxValue;
            Value = initialValue;
        }

        /// <summary>
        /// Минимально допустимое значение.
        /// </summary>
        public double MinValue { get; }

        /// <summary>
        /// Максимально допустимое значение.
        /// </summary>
        public double MaxValue { get; }

        /// <summary>
        /// Текущее значение параметра.
        /// </summary>
        public double Value
        {
            get
            {
                return _value;
            }

            set
            {
                if (!IsInRange(value))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        $"Значение должно быть в диапазоне от {MinValue} до {MaxValue}.");
                }

                _value = value;
            }
        }

        /// <summary>
        /// Проверяет, входит ли значение в диапазон параметра.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <returns>True, если значение допустимо.</returns>
        public bool IsInRange(double value)
        {
            return value >= MinValue && value <= MaxValue;
        }
    }
}
