using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace GSK_kursach
{
    //Класс представляет собой абстрактный базовый класс, который определяет интерфейс для различных типов фигур
    public abstract class Figure
    {
        //Метод предназначен для визуализации фигуры. Он принимает объект Graphics и объект Pen, который используется для рисования фигуры
        public abstract void Draw(Graphics graphics, Pen pen);

        //Метод, который возвращает true, если указанная точка PointF находится внутри фигуры, и false в противном случае. Этот метод используется для определения, была ли выбрана фигура мышью (выделение фигуры)
        public abstract bool ThisFigure(PointF point);

        //Метод, который возвращает границы фигуры для алгоритма удаления невидимых линий (ТМО). Возвращаемые списки Xl и Xr представляют левые и правые границы фигуры (получение границ для ТМО)
        public abstract (List<Point> Xl, List<Point> Xr) GetBorders();

        //Метод, возвращающий центр фигуры в виде объекта PointF. Центр используется для различных операций, таких как поворот относительно центра (центр фигуры)
        public abstract PointF GetCenter();

        //Метод для перемещения фигуры на указанные значения dx и dy. (плоскопараллельное перемещение)
        public abstract void Move(int dx, int dy);

        //Метод, выполняющий поворот фигуры относительно ее центра на указанный угол angle (поворот относительно центра фигуры на указанный угол)
        public abstract void Turn(double angle);

        //Метод для масштабирования фигуры по осям X и Y на указанные коэффициенты sx и sy
        public abstract void Scale(double sx, double sy);
    }
}
