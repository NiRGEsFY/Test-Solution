namespace FirstSolution.Exceptions
{
    public class InitialLocateException : Exception
    {
        public InitialLocateException(int row, string locate)
            : base($"Locate exception into: {row}; locate: {locate}") { }
    }
}
