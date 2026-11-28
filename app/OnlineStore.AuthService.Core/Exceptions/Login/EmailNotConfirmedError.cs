namespace OnlineStore.AuthService.Core.Exceptions.Login;

public class EmailNotConfirmedError : BaseErrorException
{
    public EmailNotConfirmedError(string message) : base(message)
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
