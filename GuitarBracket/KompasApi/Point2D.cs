using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KompasApi
{
    /// <summary>
    /// Точка на плоскости эскиза (координаты в миллиметрах).
    /// </summary>
    //TODO: XML-comments
    public struct Point2D
    {
        /// <summary>
        /// Создаёт точку.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Координата X.
        /// </summary>
        public double X { get; }

        /// <summary>
        /// Координата Y.
        /// </summary>
        public double Y { get; }
    }
}
