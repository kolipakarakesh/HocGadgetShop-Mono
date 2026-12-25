namespace HocGadgetShopAPI.Models
{
    public class CustomerDtoRequest
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string Email { get; set; }
    }
}


