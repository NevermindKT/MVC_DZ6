namespace MVC_TAGHELPERS.Models
{
    public class MatrixViewModel
    {
        public int Size { get; set; } = 2;
        public string Operation { get; set; }

        public List<List<int>> MatrixA { get; set; }
        public List<List<int>> MatrixB { get; set; }
        public List<List<int>> Result { get; set; }
    }

}