namespace AIManual.Api.Core.Options
{
    public class FoundryAgentOptions
    {
        public const string SectionName = "FoundryAgent";
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public string AgentName { get; set; }
        public List<string> SupportedLanguages { get; set; }

        public FoundryAgentOptions()
        {
            Endpoint = ApiKey = AgentName = string.Empty;
            SupportedLanguages = new List<string>{ "en", "hi", "es", "ar"};
        }
    }
}
