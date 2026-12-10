using ApplicationLab6;
using Chess.ChessPieces;
using Chess.Exeptions;
using Chess.Factories;
using Chess.General;

namespace Chess
{
    /// <summary>
    /// Тесты шахмат
    /// </summary>
    internal class Tests
    {
        
        //============
        public static void FirstTest()
        {
            //Game g = new Game();
            //g.ShowField();

            //ChessPiece ch1 = new ChessPiece(new int[1] { 1 }, new int[1] { 1 }, 1, null);

            //g.selectedPiece = ch1;
            //g.ReplacePiece(2, 2);

            //Clear();
            //g.ShowField();
            //Pause();

            //g.SelectPiece(2, 2);
            //g.ReplacePiece(3, 3);

            //Clear();
            //g.ShowField();
            //Pause();
        }
        public static void MainTest()
        {
            Game g = GameGetter.GetTestVariant();

            
        }
        
    }
}
