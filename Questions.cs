using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2
{
    public class Questions
    {
        // The text of the quiz question
        public string Text { get; set; }

        // The correct answer to the question
        public string CorrectAnswer { get; set; }

        // A list of wrong answer options for the question
        public List<string> WrongAnswer { get; set; }
    }
}
