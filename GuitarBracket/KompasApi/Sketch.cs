using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kompas6API5;

namespace KompasApi
{

    /// <summary>
    /// Эскиз в документе КОМПАС-3D.
    /// </summary>
    public class Sketch
    {
        /// <summary>
        /// Создаёт эскиз.
        /// </summary>
        /// <param name="entity">Объект эскиза в модели КОМПАС-3D.</param>
        /// <param name="definition">Определение эскиза (плоскость, режим редактирования).</param>
        /// <param name="editor">Двумерный документ для рисования геометрии в эскизе.</param>
        //TODO: XML-comments
        internal Sketch(
            ksEntity entity,
            ksSketchDefinition definition,
            ksDocument2D editor)
        {
            Entity = entity;
            Definition = definition;
            Editor = editor;
        }

        /// <summary>
        /// Объект эскиза в модели КОМПАС-3D.
        /// </summary>
        internal ksEntity Entity { get; }

        /// <summary>
        /// Определение эскиза: плоскость, начало и завершение редактирования.
        /// </summary>
        internal ksSketchDefinition Definition { get; }

        /// <summary>
        /// Двумерный документ, в котором строятся отрезки и окружности эскиза.
        /// </summary>
        internal ksDocument2D Editor { get; }
    }
}

