using Microsoft.ML.Data;

namespace Coborzan_Tudor_Lab6.Models
{
    public class MovieRatingData
    {
        [LoadColumn(0)]
        public float userId { get; set; }
        [LoadColumn(1)]
        public float movieId { get; set; }
        [LoadColumn(2)]
        public float label { get; set; }
    }
}
