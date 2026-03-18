namespace SistemaLibreriaMVC.ViewModels
{
    public class PaisApi
    {
        public string? Country { get; set; }
    }
    public class PaisApiResponse
    {
        public bool Error { get; set; }
        public string? Msg { get; set; }
        public List<PaisApi>? Data { get; set; } 
    }
}
