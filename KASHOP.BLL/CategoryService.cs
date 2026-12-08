using KASHOP.BLL.Common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace KASHOP.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repo;

        public CategoryService(IGenericRepository<Category> repo ) 
        {
            _repo = repo;
        }

        public async Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _repo.GetAsync(
                includes: [c => c.Translations],
                cancellationToken: cancellationToken
                );
            return categories.Adapt<List<CategoryResponse>>();
        }
        public async Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _repo.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                cancellationToken: cancellationToken

                );
            if (category == null)
                return Result<CategoryResponse>.NotFound(["Category Not Found"]);
            return Result<CategoryResponse>.Success(category.Adapt<CategoryResponse>());
        }


        public async Task<Result<bool>> CreateAsync(CategoryRequest request , CancellationToken cancellationToken = default)
        {
           //شرط اول ما يعمل (كرييت) يفحص هل اللغة موجود
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must be an 'en' , 'ar' "]);

            var names = request.Translations.Select(t => t.Name.ToLower()).ToList();
            var existing = await _repo.GetOneAsync(
                filter: c => c.Translations.Any(t => names.Contains(t.Name.ToLower()))
                );

            if (existing != null) 
                return Result<bool>.Conflict(["Category name already exists"]);

            var category = request.Adapt<Category>();
            await _repo.CreateAsync(category, cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> UpdateAsync(int id, CategoryRequest request, CancellationToken cancellationToken = default)
        {
            //فحص هل اللغة موجودة ام لا ؟
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must be an 'en' , 'ar' "]);
            var category = await _repo.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
                );

            if (category is null)
                // اذا كانت فاضية برجع رسالة الخطأ
                return Result<bool>.NotFound(["Category Not Found"]);
            //فحص الاسم 
            var names = request.Translations.Select(t=>t.Name.ToLower()).ToList();
            //فحص الاسم ومقارنته مع الاسم الجديد المراد التعديل اليه
            var duplicate = await _repo.GetOneAsync(
                //تم الحص من خلال الاي دي حتى لايقوم بفحص الكاتيجوري باكملها 
                c => c.Id != id && c.Translations.Any(t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
                );

            if(duplicate != null)
            {
                return Result<bool>.Conflict(["A Category With this name is already exists"]);
            }
            category.Status = request.Status;

            foreach (var translation in request.Translations) 
            {
                var existingTranslation = category.Translations.FirstOrDefault(t => t.Language == translation.Language);
                existingTranslation.Name = translation.Name;
            }

            await _repo.UpdateAsync(category, cancellationToken);
            return Result<bool>.Success(true);

        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _repo.GetOneAsync(
                filter: c => c.Id == id,
                cancellationToken: cancellationToken
                );

            if (category is null)
                return Result<bool>.NotFound(["Category Not Found"]);

            var hasProducts = await _repo.GetOneAsync(c => c.Id == id && c.Products.Any());
            if (hasProducts != null)
                return Result<bool>.Conflict(["Can`t Delete Category that has products"]);

            await _repo.RemoveAsync(category, cancellationToken);
            return Result<bool>.Success(true);
        }
        private static bool AreTranslationsValid(List<CategoryTranslationRequest> translations)
        {
            var languages = translations.Select(x => x.Language).ToList();
            if (languages.Distinct().Count() != languages.Count) return false;

            return languages.Count == SupportedLanguages.Languages.Length 
                && SupportedLanguages.Languages.All(lang => languages.Contains(lang));
        }

        public Task<CategoryResponse?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
