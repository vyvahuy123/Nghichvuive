using BE.Models;

namespace BE.Service.Categorys
{
    public interface ICategoryService
    {
        List<Category> GetAllCategories();
        bool AddCategory(Category category);
        bool UpdateCategory(Category category);
        bool RemoceCategory(Category category);
    }
}
