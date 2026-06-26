using System.Collections.Generic;

namespace Part2

{
    public class Question

    {
        // The text of the quiz question
        public string Text { get; set; }

        // The correct answer to the question
        public string correctAnswer { get; set; }

        // A list of wrong answer options for the question
        public List<string> wrongAnswer { get; set; }
    }
}