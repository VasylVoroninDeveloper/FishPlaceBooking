using AutoMapper;
using FishPlaceBooking.Application.Features.Documents.Commands.AddEdit;
using FishPlaceBooking.Application.Features.Documents.Queries.GetById;
using FishPlaceBooking.Domain.Entities.Misc;

namespace FishPlaceBooking.Application.Mappings
{
    public class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            CreateMap<AddEditDocumentCommand, Document>().ReverseMap();
            CreateMap<GetDocumentByIdResponse, Document>().ReverseMap();
        }
    }
}