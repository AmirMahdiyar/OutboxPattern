using OutboxPattern.Domain.Base;
using OutboxPattern.Domain.Contracts;
using OutboxPattern.Domain.Events.AccountEvents;

namespace OutboxPattern.Domain.Entities
{
    public class Account : BaseEntity<Guid>
    {
        private List<ISnapShot> _accountSnapShots = new();
        public Account(string name, string lastName, string phoneNumber)
        {
            Id = Guid.NewGuid();
            Name = name;
            LastName = lastName;
            PhoneNumber = phoneNumber;

            AddEvent(new AccountCreated(this.Id, this.Name, this.PhoneNumber));
        }

        private Account() { } //For ef

        public string Name { get; private set; }
        public string LastName { get; private set; }
        public string PhoneNumber { get; private set; }


        public IEnumerable<ISnapShot> AccountSnapShots => _accountSnapShots.AsReadOnly();

        public Wallet Wallet { get; private set; }

        public void UndoInformation()
        {
            var snapshot = _accountSnapShots
                                .OrderByDescending(x => x.GetDateTime())
                                .FirstOrDefault();

            if (snapshot is null)
                throw new InvalidOperationException("Last State Not Found !");

            Name = snapshot.GetName();
            LastName = snapshot.GetLastName();
            PhoneNumber = snapshot.GetPhoneNumber();

        }
    }
}
