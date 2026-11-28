namespace OnlineStore.AuthService.Core.Exceptions.Registration;

public class EmailAlreadyConfirmed : BaseErrorException
{
    public EmailAlreadyConfirmed(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "EMAIL_ALREADY_CONFIRMED";
        }
    }
}
