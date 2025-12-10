namespace LanguageService.Dtos
{
    public class LanguageDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
