using LanguageService.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LanguageService.Services
{
    public interface ILanguageService
    {
        Task<IEnumerable<LanguageDto>> GetLanguages(bool? isActive = true);
        Task<LanguageDto> getLanguage(int id);
        Task<LanguageDto> getLanguageByCode(string code);
        Task<LanguageExistsDto> Exists(string code);
        Task<LanguageDto> Create(LanguageCreateDto dto);
        Task<bool> Update(int id, LanguageUpdateDto dto);

    }
}
