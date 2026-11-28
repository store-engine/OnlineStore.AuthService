namespace OnlineStore.AuthService.Core.Exceptions.Registration;

public class UserNotExistError : BaseErrorException
{
    public UserNotExistError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "USER_NOT_EXIST";
        }
    }
}
