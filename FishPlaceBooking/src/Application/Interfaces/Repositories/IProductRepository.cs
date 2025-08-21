using System.Threading.Tasks;

namespace FishPlaceBooking.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<bool> IsBrandUsed(int brandId);
    }
}