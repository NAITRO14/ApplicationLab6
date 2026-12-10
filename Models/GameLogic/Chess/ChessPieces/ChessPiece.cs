using Chess.General;
using System;
using System.Collections.Generic;

namespace Chess.ChessPieces
{
    /// <summary>
    /// Фигура на игровом поле, является родителем конкретных фигур
    /// </summary>
    public abstract class ChessPiece
    {
        public bool IsItMyFirstGo
        {
            get;
            set;
        } = true;
        protected List<FieldSquare> whereIcanGo = new List<FieldSquare>();
        public IReadOnlyList<FieldSquare> WhereICanGo { get => whereIcanGo; }
        public FieldSquare currentSquare { get; protected set; } = null;
        public Team myTeam { get; protected set; }
        public char mySymbol { get; protected set; }
        protected bool isDisposed { get; private set; } = false;

        /// <summary>
        /// Пересчитать свой доступные клетки и записать в whereIcanGo
        /// </summary>
        /// <param name="sender">field</param>
        /// <param name="a"></param>
        public abstract void CheckMyPath(object sender, EventArgs a);

        /// <summary>
        /// Проверить, входит ли переданная клетка в число клеток, куда фигура может сходить
        /// </summary>
        /// <param name="fs">Клетка, которую нужно проверить</param>
        /// <returns>Входит ли клетка в доступные для хода</returns>
        public bool IsSquareInMyPath(FieldSquare fs)
        {
            foreach (var item in whereIcanGo)
            {
                if (item == fs) return true;
            }
            return false;
        }

        /// <summary>
        /// Поменять текущую клетку
        /// </summary>
        /// <param name="fs">Новая клетка</param>
        public void ChangeCurrentSquare(FieldSquare fs)
        {
            currentSquare = fs;
        }
        /// <summary>
        /// откулючить фигуру
        /// </summary>
        public void Dispose()
        {
            myTeam.RemovePiece();
            isDisposed = true;
        }
        /// <summary>
        /// Преобразовать sender к Field, если он является Field
        /// </summary>
        /// <param name="sender">Предпологаемое игровое поле</param>
        /// <returns>Игровое поле</returns>
        /// <exception cref="ArgumentException"></exception>
        public Field GetField(object sender)
        {
            Field field;
            if (sender != null && sender is Field) field = (Field)sender;
            else throw new ArgumentException("Ошибка при приведении отп" +
                "равителя");

            return field;
        }

        /// <summary>
        /// Проверить существует ли хотяды одна клетка, куда фигура может пойти
        /// </summary>
        /// <returns>Сущетсвуют ли пути</returns>
        public bool IsThereAnySquaresIcanGo()
        {
            return whereIcanGo.Count == 0 ? false : true;
        }

        /// <summary>
        /// Атакует ли конкретная фигура переданную клетку
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public abstract bool AttacksSquare(FieldSquare fs, Field field);
        //========================

        /// <summary>
        /// Инициализация фигуры
        /// </summary>
        protected void InitPiece()
        {
            myTeam.AddPiece();
        }
    }
}
