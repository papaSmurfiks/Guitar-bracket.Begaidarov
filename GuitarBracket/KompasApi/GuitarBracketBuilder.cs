using Core;
using KompasApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuitarBracket.KompasApi
{

    /// <summary>
    /// Строит 3D-модель кронштейна для гитары.
    /// </summary>
    public class GuitarBracketBuilder
    {
<<<<<<< HEAD

        /// <summary>
        /// Толщина кронштейна S, мм (номинальная толщина листового оргстекла).
        /// </summary>
        private const double Thickness = 6;

        /// <summary>
        /// Диаметр крепёжных отверстий d, мм.
        /// </summary>
        private const double HoleDiameter = 4;

        /// <summary>
        /// Вертикальный отступ центров отверстий от верхнего края h1, мм.
        /// </summary>
        private const double HoleTopOffset = 15;

        /// <summary>
        /// Горизонтальный отступ центров отверстий от бокового края b2, мм.
        /// </summary>
        private const double HoleSideOffset = 25;

        /// <summary>
        /// Обёртка над API КОМПАС-3D для создания документа, эскизов и операций.
        /// </summary>
=======
        //TODO: XML-comments
        private const double Thickness = 6;

        //TODO: XML-comments
        private const double HoleDiameter = 4;

        //TODO: XML-comments
        private const double HoleTopOffset = 15;

        //TODO: XML-comments
        private const double HoleSideOffset = 25;

        //TODO: XML-comments
>>>>>>> c188bacf61d949d60241eb3018d81e3b7ff1daa9
        private readonly Kompas3DWrapper _wrapper = new Kompas3DWrapper();

        /// <summary>
        /// Строит модель кронштейна.
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        public void Build(BracketParameters parameters)
        {
            _wrapper.OpenCAD();
            _wrapper.CreateDocument();
            BuildBase(parameters);
            BuildSlot(parameters);
            BuildMountingHoles(parameters);
        }

        /// <summary>
        /// Строит L-образное основание.
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        public void BuildBase(BracketParameters parameters)
        {
            double length = parameters.GetValue(ParameterType.Length);
            double height = parameters.GetValue(ParameterType.Height);
            double width = parameters.GetValue(ParameterType.Width);

            Point2D[] profile =
            {
                new Point2D(0, 0),
                new Point2D(length, 0),
                new Point2D(length, Thickness),
                new Point2D(Thickness, Thickness),
                new Point2D(Thickness, height),
                new Point2D(0, height),
            };

            Sketch sketch = _wrapper.CreateSketch(PlaneType.XOY);
            for (int i = 0; i < profile.Length; i++)
            {
                _wrapper.CreateLine(profile[i], profile[(i + 1) % profile.Length]);
            }

            _wrapper.EndSketch();
            _wrapper.Extrusion(sketch, width, true);
        }

        /// <summary>
        /// Вырезает паз под гриф (открыт с переднего края).
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        public void BuildSlot(BracketParameters parameters)
        {
            double length = parameters.GetValue(ParameterType.Length);
            double slotDepth = parameters.GetValue(ParameterType.SlotDepth);
            double slotWidth = parameters.GetValue(ParameterType.SlotWidth);

            Sketch sketch = _wrapper.CreateSketch(PlaneType.XOZ);
            _wrapper.CreateRectangle(
                new Point2D(length - slotDepth, -slotWidth / 2),
                slotDepth,
                slotWidth);
            _wrapper.EndSketch();
            _wrapper.CutExtrusion(sketch, true);
        }

        /// <summary>
        /// Вырезает два крепёжных отверстия в задней стенке.
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        public void BuildMountingHoles(BracketParameters parameters)
        {
            double height = parameters.GetValue(ParameterType.Height);
            double width = parameters.GetValue(ParameterType.Width);

            double holeX = (width / 2) - HoleSideOffset;

            // На плоскости YOZ ось Y эскиза направлена противоположно оси Y модели,
            // поэтому высота берётся со знаком минус.
            double holeY = -(height - HoleTopOffset);

            Sketch sketch = _wrapper.CreateSketch(PlaneType.YOZ);
            _wrapper.CreateCircle(new Point2D(-holeX, holeY), HoleDiameter / 2);
            _wrapper.CreateCircle(new Point2D(holeX, holeY), HoleDiameter / 2);
            _wrapper.EndSketch();
            _wrapper.CutExtrusion(sketch, true);
        }
    }
}
