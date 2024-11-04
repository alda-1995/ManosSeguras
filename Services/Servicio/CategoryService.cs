using DB;
using DB.Helpers;
using DB.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Servicio
{
    public class CategoryService : ICategory
    {
        private readonly BdContext _bdContext;
        public CategoryService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }
        public async Task<(bool result, string message)> AddCategory(CategoryViewModel categoryView)
        {
            try
            {
                var exist = await _bdContext.Category.Where(c => c.Name.ToLower() == categoryView.Name.ToLower()).FirstOrDefaultAsync();

                if (exist != null)
                {
                    return (false, ConstMessage.Duplicated);
                }

                var category = new Category()
                {
                    Name = categoryView.Name,
                    IsActive = categoryView.IsActive,
                    Slug = categoryView.Slug
                };
                await _bdContext.Category.AddAsync(category);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<(bool result, string message)> DeleteCategory(int id)
        {
            try
            {
                var categoryDelete = await _bdContext.Category.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (categoryDelete == null)
                {
                    return (false, ConstMessage.NotFound);
                }

                var existCategoryInProfiles = await _bdContext.UserProfiles.Where(c => c.CategoryId == categoryDelete.Id).FirstOrDefaultAsync();
                if (existCategoryInProfiles != null)
                {
                    return (false, "La categoría ya ha sido asignada.");
                }

                _bdContext.Category.Remove(categoryDelete);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<CategoryViewModel?> DetailCategory(int ?id)
        {
            try
            {
                return await _bdContext.Category.Where(c => c.Id == id)
                .Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Slug = c.Slug
                }).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<CategoryViewModel>> GetAllCategories()
        {
            try
            {
                return await _bdContext.Category.Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Slug = c.Slug
                }).ToListAsync();
            }
            catch (Exception ex)
            {
                return new List<CategoryViewModel>();
            }
        }

        public async Task<List<CategoryViewModel>> GetCategoriesByActive(bool isActive)
        {
            try
            {
                return await _bdContext.Category.Where(c => c.IsActive == isActive).Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                    Slug = c.Slug
                }).ToListAsync();
            }
            catch (Exception ex)
            {
                return new List<CategoryViewModel>();
            }
        }

        public async Task<(bool result, string message)> UpdateCategory(CategoryViewModel categoryView)
        {
            try
            {
                var categoryUpdate = await _bdContext.Category.Where(c => c.Id == categoryView.Id).FirstOrDefaultAsync();
                if (categoryUpdate == null)
                {
                    return (false, ConstMessage.NotFound);
                }

                categoryUpdate.Name = categoryView.Name;
                categoryUpdate.IsActive = categoryView.IsActive;
                categoryUpdate.Slug = categoryView.Slug;

                _bdContext.Category.Update(categoryUpdate);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Updated);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoUpdated);
            }
        }
    }
}
