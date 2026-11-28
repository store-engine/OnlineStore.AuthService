namespace OnlineStore.AuthService.Core.Exceptions.Registration;

public class EmailNotConfirmed : BaseErrorException
{
    public EmailNotConfirmed(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "EMAIL_NOT_CONFIRMED";
        }
    }
}
