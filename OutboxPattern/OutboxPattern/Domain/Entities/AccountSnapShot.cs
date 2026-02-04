
using OutboxPattern.Domain.Contracts;

namespace OutboxPattern.Domain.Entities
{
    public class AccountSnapShot : ISnapShot
    {
        public AccountSnapShot(string name, string lastName, string phoneNumber)
        {
            _name = name;
            _lastName = lastName;
            _phoneNumber = phoneNumber;
            _dateOfSnapShot = DateTime.Now;
        }

        private string _name { get; }
        private string _lastName { get; }
        private string _phoneNumber { get; }
        private DateTime _dateOfSnapShot { get; }


        public DateTime GetDateTime() => _dateOfSnapShot;
        public string GetName() => _name;
        public string GetLastName() => _lastName;
        public string GetPhoneNumber() => _phoneNumber;


    }
}
