using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2
{
    public class Training
    {
        private MLContext mlContext = new MLContext();
        private ITransformer model;
        private PredictionEngine<TrainingData, AnswerPrediction> predictionEngine;

        ArrayList reply = new ArrayList();
        ArrayList ignore = new ArrayList();





        // Training data class
        public class TrainingData
        {
            public string Question { get; set; }
            public string Answer { get; set; }
        }

    }
}
