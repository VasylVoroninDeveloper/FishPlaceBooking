using AutoMapper;
using FishPlaceBooking.Application.Features.DocumentTypes.Commands.AddEdit;
using FishPlaceBooking.Application.Features.DocumentTypes.Queries.GetAll;
using FishPlaceBooking.Application.Features.DocumentTypes.Queries.GetById;
using FishPlaceBooking.Domain.Entities.Misc;

namespace FishPlaceBooking.Application.Mappings
{
    public class DocumentTypeProfile : Profile
    {
        public DocumentTypeProfile()
        {
            CreateMap<AddEditDocumentTypeCommand, DocumentType>().ReverseMap();
            CreateMap<GetDocumentTypeByIdResponse, DocumentType>().ReverseMap();
            CreateMap<GetAllDocumentTypesResponse, DocumentType>().ReverseMap();
        }
    }
}