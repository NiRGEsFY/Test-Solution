namespace FirstSolution.Exceptions
{
    public class NotFoundPlatformsByLocate : Exception
    {
        public NotFoundPlatformsByLocate(string locate)
            :base($"{locate} not found in memory or {locate} not countain any platform"){ }
    }
}
