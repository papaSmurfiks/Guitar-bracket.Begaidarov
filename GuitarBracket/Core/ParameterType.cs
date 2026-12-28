using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    /// <summary>
    /// Тип изменяемого параметра кронштейна.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>Длина кронштейна L.</summary>
        Length,

        /// <summary>Высота кронштейна H.</summary>
        Height,

        /// <summary>Ширина кронштейна B.</summary>
        Width,

        /// <summary>Глубина паза l1.</summary>
        SlotDepth,

        /// <summary>Ширина паза b1.</summary>
        SlotWidth,

        /// <summary>Радиус скругления внешних углов.</summary>
        OuterFilletRadius,

        /// <summary>Радиус скругления дна паза.</summary>
        SlotFilletRadius,
    }
}
