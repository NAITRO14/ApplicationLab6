using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLab6.EventArguments
{
    /// <summary>
    /// Класс, используемый формой GuessAnswer, каждый конструктор нужен для конкретной ситуации
    /// </summary>
    public class CheckAnswerArguments : EventArgs
    {
        public int MaxAttempts { get; private set; }
        public string UsersAnswer { get; private set; }
        public string Aarg { get; private set; }
        public string Barg { get; private set; }
        public CheckAnswerArguments(string line) { UsersAnswer = line; }
        public CheckAnswerArguments(string a, string b) { Aarg = a; Barg = b; }
        public CheckAnswerArguments(int _att) {  MaxAttempts = _att; }
    }
}
