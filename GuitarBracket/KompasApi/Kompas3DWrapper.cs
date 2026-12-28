using Kompas6API5;
using Kompas6Constants3D;
using KompasApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GuitarBracket.KompasApi
{
    /// <summary>
    /// Обёртка над API КОМПАС-3D.
    /// </summary>
    public class Kompas3DWrapper
    {
        /// <summary>
        /// Идентификатор COM-приложения КОМПАС-3D в реестре (ProgID).
        /// </summary>
        private const string ProgId = "KOMPAS.Application.5";

        /// <summary>
        /// Номер стиля линии «Основная» в КОМПАС-3D.
        /// </summary>
        private const int MainLineStyle = 1;

        /// <summary>
        /// Главный объект API КОМПАС-3D (приложение).
        /// </summary>
        private KompasObject _kompas;

        /// <summary>
        /// Текущий трёхмерный документ.
        /// </summary>
        private ksDocument3D _document;

        /// <summary>
        /// Деталь (верхний компонент) текущего документа.
        /// </summary>
        private ksPart _part;

        /// <summary>
        /// Эскиз, который сейчас редактируется. Равен null, если редактирование не начато.
        /// </summary>
        private Sketch _currentSketch;


        /// <summary>
        /// Угол уклона при выдавливании, градусы (уклон не используется).
        /// </summary>
        private const double NoDraft = 0;

        /// <summary>
        /// Направление уклона наружу (при нулевом уклоне не влияет на результат).
        /// </summary>
        private const bool DraftOutward = false;

        /// <summary>
        /// Признак первого направления выдавливания.
        /// </summary>
        private const bool FirstDirection = true;

        /// <summary>
        /// Признак второго направления выдавливания.
        /// </summary>
        private const bool SecondDirection = false;


        private const short CounterClockwise = 1;

        /// <summary>
        /// Подключается к запущенному КОМПАС-3D или запускает его.
        /// </summary>
        public void OpenCAD()
        {
            if (_kompas != null)
            {
                try
                {
                    _kompas.Visible = true;
                    return;
                }
                catch (COMException)
                {
                    _kompas = null;
                }
            }

            Type kompasType = Type.GetTypeFromProgID(ProgId);
            if (kompasType == null)
            {
                throw new InvalidOperationException(
                    "КОМПАС-3D не найден: не зарегистрирован ProgID " + ProgId + ".");
            }

            try
            {
                _kompas = (KompasObject)Marshal.GetActiveObject(ProgId);
            }
            catch (COMException)
            {
                _kompas = (KompasObject)Activator.CreateInstance(kompasType);
            }

            _kompas.Visible = true;
            _kompas.ActivateControllerAPI();
        }

        /// <summary>
        /// Создаёт новый документ «Деталь».
        /// </summary>
        public void CreateDocument()
        {
            if (_kompas == null)
            {
                throw new InvalidOperationException("КОМПАС-3D не открыт.");
            }

            _document = (ksDocument3D)_kompas.Document3D();
            if (!_document.Create(false, true))
            {
                throw new InvalidOperationException(
                    "Не удалось создать документ «Деталь».");
            }

            _part = (ksPart)_document.GetPart((short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создаёт эскиз на плоскости и входит в режим редактирования.
        /// </summary>
        /// <param name="plane">Плоскость эскиза.</param>
        /// <returns>Созданный эскиз.</returns>
        public Sketch CreateSketch(PlaneType plane)
        {
            EnsureDocument();

            var planeEntity = (ksEntity)_part.GetDefaultEntity(GetPlaneId(plane));
            ksEntity sketchEntity = CreateEntity(Obj3dType.o3d_sketch);
            var definition = (ksSketchDefinition)sketchEntity.GetDefinition();
            definition.SetPlane(planeEntity);
            CreateOrThrow(sketchEntity, "эскиз");

            var editor = (ksDocument2D)definition.BeginEdit();
            _currentSketch = new Sketch(sketchEntity, definition, editor);
            return _currentSketch;
        }

        /// <summary>
        /// Завершает редактирование текущего эскиза.
        /// </summary>
        public void EndSketch()
        {
            if (_currentSketch == null)
            {
                return;
            }

            _currentSketch.Definition.EndEdit();
            _currentSketch = null;
        }

        /// <summary>
        /// Создаёт отрезок в текущем эскизе.
        /// </summary>
        /// <param name="point1">Начальная точка.</param>
        /// <param name="point2">Конечная точка.</param>
        public void CreateLine(Point2D point1, Point2D point2)
        {
            EnsureSketch();
            _currentSketch.Editor.ksLineSeg(
                point1.X,
                point1.Y,
                point2.X,
                point2.Y,
                MainLineStyle);
        }

        /// <summary>
        /// Создаёт прямоугольник в текущем эскизе.
        /// </summary>
        /// <param name="startPoint">Нижний левый угол.</param>
        /// <param name="width">Размер вдоль оси X эскиза.</param>
        /// <param name="height">Размер вдоль оси Y эскиза.</param>
        public void CreateRectangle(Point2D startPoint, double width, double height)
        {
            var bottomRight = new Point2D(startPoint.X + width, startPoint.Y);
            var topRight = new Point2D(startPoint.X + width, startPoint.Y + height);
            var topLeft = new Point2D(startPoint.X, startPoint.Y + height);

            CreateLine(startPoint, bottomRight);
            CreateLine(bottomRight, topRight);
            CreateLine(topRight, topLeft);
            CreateLine(topLeft, startPoint);
        }

        /// <summary>
        /// Создаёт окружность в текущем эскизе.
        /// </summary>
        /// <param name="center">Центр.</param>
        /// <param name="radius">Радиус.</param>
        public void CreateCircle(Point2D center, double radius)
        {
            EnsureSketch();
            _currentSketch.Editor.ksCircle(center.X, center.Y, radius, MainLineStyle);
        }

        /// <summary>
        /// Выдавливает эскиз (операция «Базовая»).
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="depth">Общая глубина выдавливания.</param>
        /// <param name="symmetric">True — симметрично в обе стороны.</param>
        public void Extrusion(Sketch sketch, double depth, bool symmetric)
        {
            ksEntity entity = CreateEntity(Obj3dType.o3d_baseExtrusion);
            var definition = (ksBaseExtrusionDefinition)entity.GetDefinition();
            definition.SetSketch(sketch.Entity);

            short blind = (short)End_Type.etBlind;

            if (symmetric)
            {
                double halfDepth = depth / 2;

                definition.directionType = (short)Direction_Type.dtBoth;
                definition.SetSideParam(FirstDirection, blind, halfDepth, NoDraft, DraftOutward);
                definition.SetSideParam(SecondDirection, blind, halfDepth, NoDraft, DraftOutward);
            }
            else
            {
                definition.directionType = (short)Direction_Type.dtNormal;
                definition.SetSideParam(FirstDirection, blind, depth, NoDraft, DraftOutward);
            }

            CreateOrThrow(entity, "выдавливание");
        }

        /// <summary>
        /// Вырезает выдавливанием в обе стороны от плоскости эскиза.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="throughAll">True — «через всё».</param>
        /// <param name="depth">Глубина в каждую сторону, если не «через всё».</param>
        public void CutExtrusion(Sketch sketch, bool throughAll, double depth = 0)
        {
            ksEntity entity = CreateEntity(Obj3dType.o3d_cutExtrusion);
            var definition = (ksCutExtrusionDefinition)entity.GetDefinition();
            definition.cut = true;
            definition.directionType = (short)Direction_Type.dtBoth;
            definition.SetSketch(sketch.Entity);

            short endType = throughAll 
                ? (short)End_Type.etThroughAll 
                : (short)End_Type.etBlind;
            definition.SetSideParam(true, endType, depth, 0, false);
            definition.SetSideParam(false, endType, depth, 0, false);

            CreateOrThrow(entity, "вырезание");
        }

        /// <summary>
        /// Возвращает идентификатор базовой плоскости КОМПАС-3D по типу плоскости.
        /// </summary>
        /// <param name="plane">Тип плоскости (XOY, XOZ или YOZ).</param>
        /// <returns>Числовой идентификатор плоскости в API КОМПАС-3D.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если передан неизвестный тип плоскости.
        /// </exception>
        private static short GetPlaneId(PlaneType plane)
        {
            switch (plane)
            {
                case PlaneType.XOY:
                    return (short)Obj3dType.o3d_planeXOY;
                case PlaneType.XOZ:
                    return (short)Obj3dType.o3d_planeXOZ;
                case PlaneType.YOZ:
                    return (short)Obj3dType.o3d_planeYOZ;
                default:
                    throw new ArgumentOutOfRangeException(nameof(plane));
            }
        }

        /// <summary>
        /// Создаёт объект в модели и выбрасывает исключение, если создание не удалось.
        /// </summary>
        /// <param name="entity">Объект КОМПАС-3D, который нужно создать.</param>
        /// <param name="name">Название объекта для сообщения об ошибке.</param>
        /// <exception cref="InvalidOperationException">
        /// Если КОМПАС-3D не смог создать объект.
        /// </exception>
        private static void CreateOrThrow(ksEntity entity, string name)
        {
            if (!entity.Create())
            {
                throw new InvalidOperationException(
                    "КОМПАС-3D не смог создать объект: " + name + ".");
            }
        }

        /// <summary>
        /// Создаёт новый объект указанного типа в текущей детали.
        /// </summary>
        /// <param name="type">Тип создаваемого объекта.</param>
        /// <returns>Созданный, но ещё не добавленный в модель объект.</returns>
        /// <exception cref="InvalidOperationException">
        /// Если документ не создан.
        /// </exception>
        private ksEntity CreateEntity(Obj3dType type)
        {
            EnsureDocument();
            return (ksEntity)_part.NewEntity((short)type);
        }

        /// <summary>
        /// Проверяет, что документ (деталь) создан.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Если документ не создан.
        /// </exception>
        private void EnsureDocument()
        {
            if (_part == null)
            {
                throw new InvalidOperationException("Документ не создан.");
            }
        }

        /// <summary>
        /// Проверяет, что текущий эскиз создан.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Если эскиз не создан.
        /// </exception>
        private void EnsureSketch()
        {
            if (_currentSketch == null)
            {
                throw new InvalidOperationException("Эскиз не создан.");
            }
        }

        /// <summary>
        /// Создаёт дугу в текущем эскизе (против часовой стрелки).
        /// </summary>
        /// <param name="center">Центр дуги.</param>
        /// <param name="radius">Радиус.</param>
        /// <param name="startAngle">Начальный угол, градусы.</param>
        /// <param name="endAngle">Конечный угол, градусы.</param>
        public void CreateArc(Point2D center, double radius, double startAngle, double endAngle)
        {
            EnsureSketch();
            _currentSketch.Editor.ksArcByAngle(
                center.X,
                center.Y,
                radius,
                startAngle,
                endAngle,
                CounterClockwise,
                MainLineStyle);
        }
    }
}
