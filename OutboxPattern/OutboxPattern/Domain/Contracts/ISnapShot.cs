namespace OutboxPattern.Domain.Contracts
{
    public interface ISnapShot
    {
        public DateTime GetDateTime();
        public string GetName();
        public string GetLastName();
        public string GetPhoneNumber();
    }
}
