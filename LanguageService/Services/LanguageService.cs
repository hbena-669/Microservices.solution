using LanguageService.Data;
using LanguageService.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LanguageService.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly AppLanguageServiceContext _context;

        public LanguageService(AppLanguageServiceContext context)
        {
            _context = context;
        }

        #region "Load"
        public async Task<IEnumerable<LanguageDto>> GetLanguages(bool? isActive = true)
        {
            try
            {
                var query = _context.Langues.AsQueryable().Where(x => x.IsActive == isActive);
                
                var languages = await query.Select(x => new LanguageDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    Libelle  = x.Libelle,
                }).ToListAsync();

                return languages;

            }catch (Exception ex)
            {
                throw;
            }
        }

        
        public async Task<LanguageDto> getLanguage(int id)
        {
            try
            {
                var lg = await _context.Langues.FindAsync(id);
                if(lg != null)
                {
                    var dto = new LanguageDto
                    {
                        Id = lg.Id,
                        Code = lg.Code,
                        IsActive = lg.IsActive,
                        Libelle = lg.Libelle
                    };
                    return dto;
                }

                return null;

            }catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<LanguageDto> getLanguageByCode(string code)
        {
            try
            {
                var lg = await _context.Langues.FirstOrDefaultAsync(l => l.Code.ToUpper() == code.ToUpper());

                if (lg != null)
                {
                    var dto = new LanguageDto
                    {
                        Id = lg.Id,
                        Code = lg.Code,
                        IsActive = lg.IsActive,
                        Libelle = lg.Libelle
                    };
                    return dto;
                }

                return null;


            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<LanguageExistsDto> Exists(string code)
        {
            try
            {
                var exists = await _context.Langues.AnyAsync(l => l.Code.ToUpper() == code.ToUpper());
                
                return (new LanguageExistsDto
                {
                    Code= code,
                    Exists = exists
                });

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        public async Task<LanguageDto> Create(LanguageCreateDto dto)
        {
            var lang = new Data.Models.Langue
            {
                Code = dto.Code,
                Libelle = dto.Libelle,
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Langues.Add(lang);
            await _context.SaveChangesAsync();

            return new LanguageDto
            {
                Id = lang.Id,
                Code = lang.Code,
                Libelle = lang.Libelle,
                IsActive = lang.IsActive
            };

        }
        /// <summary>
        /// Update Langue
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> Update(int id, LanguageUpdateDto dto)
        {
            try
            {
                var lg = await _context.Langues.FindAsync(id);
                if (lg == null) return false;
                
                lg.Libelle = dto.Libelle;
                lg.IsActive = dto.IsActive;
                lg.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;

            }catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
