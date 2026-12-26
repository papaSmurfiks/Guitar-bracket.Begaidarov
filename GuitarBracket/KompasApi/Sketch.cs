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

        internal ksEntity Entity { get; }

        internal ksSketchDefinition Definition { get; }

        internal ksDocument2D Editor { get; }
    }
}

