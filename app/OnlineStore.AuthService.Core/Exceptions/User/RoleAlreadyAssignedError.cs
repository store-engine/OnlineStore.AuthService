namespace OnlineStore.AuthService.Core.Exceptions.User;

public class RoleAlreadyAssignedError: BaseErrorException
{
    public RoleAlreadyAssignedError(string message): base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "ROLE_ALREADY_ASSIGNED";
        }
    }
}