using FishPlaceBooking.Application.Interfaces.Repositories;
using FishPlaceBooking.Domain.Entities.Catalog;

namespace FishPlaceBooking.Infrastructure.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly IRepositoryAsync<Brand, int> _repository;

        public BrandRepository(IRepositoryAsync<Brand, int> repository)
        {
            _repository = repository;
        }
    }
}