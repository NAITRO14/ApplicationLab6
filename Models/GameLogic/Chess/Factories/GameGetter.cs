using Chess.General;
using Chess.ChessPieces;


namespace Chess.Factories
{
    /// <summary>
    /// Класс предоставляющий различные базовые расстановки фигур на поле, каждый метод возвращает настроенный класс игры Game
    /// </summary>
    internal class GameGetter
    {
        public static Game GetTestVariant()
        {
            Field f = new Field();
            Game g = new Game(f);


            f.AddPieceInGame(new PawnPiece(g.team1, f.GetSquare(2, 2)));
            f.AddPieceInGame(new PawnPiece(g.team2, f.GetSquare(3, 3)));
            f.AddPieceInGame(new KnightPiece(g.team1, f.GetSquare(5, 5)));
            f.AddPieceInGame(new KingPiece(g.team2, f.GetSquare(0, 0)));
            f.AddPieceInGame(new KingPiece(g.team1, f.GetSquare(7, 7)));
            f.AddPieceInGame(new QueenPiece(g.team1, f.GetSquare(6, 7)));
            f.AddPieceInGame(new Bishop(g.team2, f.GetSquare(2, 3)));

            return g;
        }

        public static Game GetScndTestVar()
        {
            Field f = new Field();
            Game g = new Game(f);

            f.AddPieceInGame(new PawnPiece(g.team2, f.GetSquare(2, 2)));
            f.AddPieceInGame(new PawnPiece(g.team1, f.GetSquare(3, 3)));
            f.AddPieceInGame(new PawnPiece(g.team2, f.GetSquare(5, 5)));
            f.AddPieceInGame(new PawnPiece(g.team1, f.GetSquare(0, 0)));
            f.AddPieceInGame(new QueenPiece(g.team1, f.GetSquare(5, 5)));

            return g;
        }
        public static Game GetMainGame()
        {
            Field f = new Field();
            Game g = new Game(f);

            for(int j = 0; j < 8; j++)
            {
                f.AddPieceInGame(new PawnPiece(g.team1, f.GetSquare(1, j)));
                f.AddPieceInGame(new PawnPiece(g.team2, f.GetSquare(6, j)));
            }

            f.AddPieceInGame(new RookPiece(g.team1, f.GetSquare(0, 0)));
            f.AddPieceInGame(new RookPiece(g.team1, f.GetSquare(0, 7)));
            f.AddPieceInGame(new RookPiece(g.team2, f.GetSquare(7, 0)));
            f.AddPieceInGame(new RookPiece(g.team2, f.GetSquare(7, 7)));

            f.AddPieceInGame(new KnightPiece(g.team1, f.GetSquare(0, 1)));
            f.AddPieceInGame(new KnightPiece(g.team1, f.GetSquare(0, 6)));
            f.AddPieceInGame(new KnightPiece(g.team2, f.GetSquare(7, 1)));
            f.AddPieceInGame(new KnightPiece(g.team2, f.GetSquare(7, 6)));

            f.AddPieceInGame(new Bishop(g.team1, f.GetSquare(0, 2)));
            f.AddPieceInGame(new Bishop(g.team1, f.GetSquare(0, 5)));
            f.AddPieceInGame(new Bishop(g.team2, f.GetSquare(7, 2)));
            f.AddPieceInGame(new Bishop(g.team2, f.GetSquare(7, 5)));

            f.AddPieceInGame(new QueenPiece(g.team1, f.GetSquare(0, 3)));
            f.AddPieceInGame(new QueenPiece(g.team2, f.GetSquare(7, 3)));

            f.AddPieceInGame(new KingPiece(g.team1, f.GetSquare(0, 4)));
            f.AddPieceInGame(new KingPiece(g.team2, f.GetSquare(7, 4)));

            return g;
        }
    }
}
