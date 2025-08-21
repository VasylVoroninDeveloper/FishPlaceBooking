using FishPlaceBooking.Application.Features.Documents.Commands.AddEdit;
using FishPlaceBooking.Application.Features.Documents.Queries.GetAll;
using FishPlaceBooking.Application.Requests.Documents;
using FishPlaceBooking.Shared.Wrapper;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Features.Documents.Queries.GetById;

namespace FishPlaceBooking.Client.Infrastructure.Managers.Misc.Document
{
    public interface IDocumentManager : IManager
    {
        Task<PaginatedResult<GetAllDocumentsResponse>> GetAllAsync(GetAllPagedDocumentsRequest request);

        Task<IResult<GetDocumentByIdResponse>> GetByIdAsync(GetDocumentByIdQuery request);

        Task<IResult<int>> SaveAsync(AddEditDocumentCommand request);

        Task<IResult<int>> DeleteAsync(int id);
    }
}