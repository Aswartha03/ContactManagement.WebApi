
using ContactManagement.Core.DTO;

namespace ContactManagement.Infrastructure.Services
{
    public interface IContactService
    {
		public ContactResponse GetContactById(int id);
		public List<ContactResponse> GetAllContacts();
		public bool DeleteContactById(int id);
		public ContactResponse UpdateContactById(int id, UpdateContactRequest request);
		public ContactResponse CreateContact(CreateContactRequest request);
	}
}
