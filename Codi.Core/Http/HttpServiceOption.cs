namespace Codi.Core.Http
{
    public class HttpServiceOption
    {
        public bool AddHeaderPropagation { get; set; } = false;
        public List<string> HeaderPropagationKeys { get; set; } = [];
        public TimeSpan? Timeout { get; set; }
    }
}
