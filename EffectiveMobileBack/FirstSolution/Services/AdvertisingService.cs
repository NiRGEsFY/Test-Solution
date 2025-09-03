using FirstSolution.Exceptions;

namespace FirstSolution.Services
{
    public class AdvertisingService
    {
        private static Dictionary<string, List<string>> _advertisingPlatformByLocation = new Dictionary<string, List<string>>();
        public async void LoadFile()
        {
            using StreamReader reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "/startLocations.txt");
            string? line;
            int rowNumber = 0;
            Dictionary<string, List<string>> initializationNewDict = new Dictionary<string, List<string>>();
            while ((line = await reader.ReadLineAsync()) != null)
            {
                rowNumber++;
                string[] slices = line.Split(':');

                if (slices.Length != 2)
                    throw new InitialLocateException(rowNumber, line);

                if (String.IsNullOrWhiteSpace(slices[0]) || String.IsNullOrWhiteSpace(slices[1]))
                    continue;

                string platform = slices[0];
                string[] locates = slices[1].Split(',');

                if (locates.Length <= 0)
                    continue;
                List<string> locatesToBe = new List<string>();
                for(int i = 0; i < locates.Length; i++)
                {
                    string locate = locates[i];
                    while (locate.Contains("/"))
                    {
                        if (locatesToBe.Contains(locate))
                        {
                            locate = locate.Remove(locate.LastIndexOf('/'));
                            continue;
                        }
                        if (initializationNewDict.TryGetValue(locate, out List<string>? platforms))
                        {
                            if(!platforms.Contains(platform))
                                platforms.Add(platform);
                        }
                        else
                            initializationNewDict.Add(locate, new List<string>() { platform });

                        locatesToBe.Add(locate);
                        locate = locate.Remove(locate.LastIndexOf('/'));
                    }
                }
            }
            _advertisingPlatformByLocation = initializationNewDict;
            return;
        }
        public List<string> GetPlatformByLocate(string locate)
        {
            if (_advertisingPlatformByLocation.TryGetValue(locate, out List<string>? answer))
                return answer;
            else
                throw new NotFoundPlatformsByLocate(locate);
        }
        
    }
}
