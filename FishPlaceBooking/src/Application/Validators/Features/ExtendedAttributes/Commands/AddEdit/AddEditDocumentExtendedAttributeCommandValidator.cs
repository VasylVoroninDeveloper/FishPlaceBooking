using FishPlaceBooking.Domain.Entities.ExtendedAttributes;
using FishPlaceBooking.Domain.Entities.Misc;
using Microsoft.Extensions.Localization;

namespace FishPlaceBooking.Application.Validators.Features.ExtendedAttributes.Commands.AddEdit
{
    public class AddEditDocumentExtendedAttributeCommandValidator : AddEditExtendedAttributeCommandValidator<int, int, Document, DocumentExtendedAttribute>
    {
        public AddEditDocumentExtendedAttributeCommandValidator(IStringLocalizer<AddEditExtendedAttributeCommandValidatorLocalization> localizer) : base(localizer)
        {
            // you can override the validation rules here
        }
    }
}