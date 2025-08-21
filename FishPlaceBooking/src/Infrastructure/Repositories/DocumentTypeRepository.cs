using FishPlaceBooking.Application.Interfaces.Repositories;
using FishPlaceBooking.Domain.Entities.Misc;

namespace FishPlaceBooking.Infrastructure.Repositories
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly IRepositoryAsync<DocumentType, int> _repository;

        public DocumentTypeRepository(IRepositoryAsync<DocumentType, int> repository)
        {
            _repository = repository;
        }
    }
}