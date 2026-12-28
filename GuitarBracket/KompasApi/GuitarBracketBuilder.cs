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

            if (parameters.IsOuterFilletEnabled)
            {
                BuildOuterFillets(parameters);
            }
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
        /// Скругляет два угла у входа в паз (на переднем торце кронштейна).
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        private void BuildSlotMouthFillets(BracketParameters parameters)
        {
            double length = parameters.GetValue(ParameterType.Length);
            double halfSlot = parameters.GetValue(ParameterType.SlotWidth) / 2;
            double radius = parameters.GetValue(ParameterType.SlotFilletRadius);

            Sketch sketch = _wrapper.CreateSketch(PlaneType.XOZ);
            DrawCornerCutout(new Point2D(length, halfSlot), -1, 1, radius);
            DrawCornerCutout(new Point2D(length, -halfSlot), -1, -1, radius);
            _wrapper.EndSketch();
            _wrapper.CutExtrusion(sketch, true);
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
            if (parameters.IsSlotFilletEnabled)
            {
                double radius = parameters.GetValue(ParameterType.SlotFilletRadius);
                DrawFilletedSlot(length - slotDepth, length, slotWidth / 2, radius);
            }
            else
            {
                _wrapper.CreateRectangle(
                    new Point2D(length - slotDepth, -slotWidth / 2),
                    slotDepth,
                    slotWidth);
            }

            _wrapper.EndSketch();
            _wrapper.CutExtrusion(sketch, true);

            if (parameters.IsSlotFilletEnabled)
            {
                BuildSlotMouthFillets(parameters);
            }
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

        /// <summary>
        /// Рисует контур паза со скруглёнными углами дна (открыт со стороны xOpen).
        /// </summary>
        /// <param name="xBottom">Координата X дна паза.</param>
        /// <param name="xOpen">Координата X открытого края.</param>
        /// <param name="halfWidth">Половина ширины паза.</param>
        /// <param name="radius">Радиус скругления.</param>
        private void DrawFilletedSlot(
            double xBottom, double xOpen, double halfWidth, double radius)
        {
            double xArc = xBottom + radius;
            double yArc = halfWidth - radius;

            _wrapper.CreateLine(new Point2D(xArc, -halfWidth), new Point2D(xOpen, -halfWidth));
            _wrapper.CreateLine(new Point2D(xOpen, -halfWidth), new Point2D(xOpen, halfWidth));
            _wrapper.CreateLine(new Point2D(xOpen, halfWidth), new Point2D(xArc, halfWidth));
            _wrapper.CreateArc(new Point2D(xArc, yArc), radius, 90, 180);
            _wrapper.CreateLine(new Point2D(xBottom, yArc), new Point2D(xBottom, -yArc));
            _wrapper.CreateArc(new Point2D(xArc, -yArc), radius, 180, 270);
        }

        /// <summary>
        /// Скругляет внешние углы: два передних угла основания и два верхних угла стенки.
        /// </summary>
        /// <param name="parameters">Параметры кронштейна.</param>
        private void BuildOuterFillets(BracketParameters parameters)
        {
            double length = parameters.GetValue(ParameterType.Length);
            double height = parameters.GetValue(ParameterType.Height);
            double halfWidth = parameters.GetValue(ParameterType.Width) / 2;
            double radius = parameters.GetValue(ParameterType.OuterFilletRadius);

            // Передние углы основания (вид сверху).
            Sketch plan = _wrapper.CreateSketch(PlaneType.XOZ);
            DrawCornerCutout(new Point2D(length, halfWidth), -1, -1, radius);
            DrawCornerCutout(new Point2D(length, -halfWidth), -1, 1, radius);
            _wrapper.EndSketch();
            _wrapper.CutExtrusion(plan, true);

            // Верхние углы стенки. На плоскости YOZ ось Y эскиза направлена вниз
            // (см. BuildMountingHoles), поэтому верхний край имеет координату -height.
            Sketch wall = _wrapper.CreateSketch(PlaneType.YOZ);
            DrawCornerCutout(new Point2D(halfWidth, -height), -1, 1, radius);
            DrawCornerCutout(new Point2D(-halfWidth, -height), 1, 1, radius);
            _wrapper.EndSketch();
            _wrapper.CutExtrusion(wall, true);
        }

        /// <summary>
        /// Рисует область между прямым углом и дугой скругления (она будет вырезана).
        /// </summary>
        /// <param name="corner">Вершина угла.</param>
        /// <param name="dirX">Направление внутрь детали по X эскиза (-1 или 1).</param>
        /// <param name="dirY">Направление внутрь детали по Y эскиза (-1 или 1).</param>
        /// <param name="radius">Радиус скругления.</param>
        private void DrawCornerCutout(Point2D corner, int dirX, int dirY, double radius)
        {
            var center = new Point2D(corner.X + (dirX * radius), corner.Y + (dirY * radius));
            var onXSide = new Point2D(center.X, corner.Y);
            var onYSide = new Point2D(corner.X, center.Y);

            _wrapper.CreateLine(corner, onXSide);
            _wrapper.CreateLine(onYSide, corner);

            // Дуга лежит в квадранте от центра к вершине угла: (-dirX, -dirY).
            double startAngle;
            if (dirX < 0 && dirY < 0)
            {
                startAngle = 0;
            }
            else if (dirX > 0 && dirY < 0)
            {
                startAngle = 90;
            }
            else if (dirX > 0 && dirY > 0)
            {
                startAngle = 180;
            }
            else
            {
                startAngle = 270;
            }

            _wrapper.CreateArc(center, radius, startAngle, startAngle + 90);
        }
    }
}
