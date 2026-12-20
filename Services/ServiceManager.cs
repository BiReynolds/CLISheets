using CLISheets.TSVHandling;

namespace CLISheets.Services
{
    public class ServiceManager
    {
        ITSVService? TSVService;
        public ITSVService GetTSVService()
        {
            if (TSVService == null)
            {
                TSVService = new TSVService();
            }
            return TSVService;
        }
    }
}