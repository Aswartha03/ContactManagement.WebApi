using AutoMapper;
using ContactManagement.Core.DTO;
using ContactManagement.Infrastructure.Data;

namespace ContactManagement.Infrastructure.Mappings
{
    public class ContactProfile  : Profile
    {
        public ContactProfile() 
        {
			// Mapping configuration from request to entity
			CreateMap<CreateContactRequest , Contact>();
			// Mapping configuration from entity to response
			CreateMap<Contact, ContactResponse>();
			// Updating the entity only if the source property is not null
			CreateMap<UpdateContactRequest, Contact>()
				.ForAllMembers(options => options.Condition((source ,destination , srcProperty) => srcProperty != null));
		}
    }
}
