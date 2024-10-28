using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface ICategory
    {
        Task<List<CategoryViewModel>> GetAllCategories();
        Task<List<CategoryViewModel>> GetCategoriesByActive(bool isActive);
        Task<(bool result, string message)> AddCategory(CategoryViewModel categoryView);
        Task<CategoryViewModel?> DetailCategory(int ?id);
        Task<(bool result, string message)> UpdateCategory(CategoryViewModel categoryView);
        Task<(bool result, string message)> DeleteCategory(int id);
    }
}
