namespace OnlineStore.AuthService.Core.Exceptions.User;

public class UserNotFoundError: BaseErrorException
{
    public UserNotFoundError(string message): base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "USER_NOT_FOUND";
        }
    }
}
