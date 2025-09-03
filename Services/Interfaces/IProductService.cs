using Brud_Application.Server.Models.DTOs;
using System.Threading.Tasks;


namespace Brud_Application.Server.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductDetailsDto> AddProductAsync(ProductDetailsDto product);
        Task<ProductSizesDto> AddSizesAsync(int id,ProductSizesDto size);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> DeleteSizeAsync(int id, int sizeId);
        Task<ProductDetailsDto> GetProductAsync(int id);
        Task<ProductDetailsDto> UpdateProductAsync(int id, ProductDetailsDto product);
        Task<ProductSizesDto> UpdateSizeAsync(int id, ProductSizesDto size);
        Task<List<ProductDetailsDto>> GetListOfProducts();
        Task<ProductSizesDto> GetSize(int id);
        Task<List<ProductSizesDto>> GetListOfProductSizes(int id);
    }
}
