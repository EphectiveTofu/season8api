using System.Security.Cryptography;
using season8api.Models;
using season8api.Models.DTO;
using season8api.Services.Context;



namespace season8api.Services;

public class UserService
{
    private readonly DataContext _context;

    public UserService(DataContext context)
    {
        _context = context;
    }

    // Need a help to check it a user exist in the DB
    public bool DoesUserExist(string username)
    {
        //Check tables to see if user exist
        //
        return _context.UserInfo.SingleOrDefault(user => user.Username == username) != null;
    }

    public bool AddUser(CreateAccountDTO userToAdd)
    {
        bool results = false;

        if (userToAdd.Username != null && !DoesUserExist(userToAdd.Username))
        {
            UserModel newUser = new UserModel();

            var HashedPassword = HashPassword(userToAdd.Password);

            newUser.Id = userToAdd.Id;
            newUser.Username = userToAdd.Username;

            newUser.Salt = HashedPassword.Salt;
            newUser.Hash = HashedPassword.Hash;

            _context.Add(newUser);
            results = _context.SaveChanges() != 0;

        }

        return results;
        //We need a hash help function to hash the password
        //Need to set newUser.Id = UserToAdd
        //Salt
        //Hash
        //Add to DataContext
        //Save changes to DB

    }

    public PasswordDTO HashPassword(string password)
    {
        //Need to create a salt
        //Need to hash the password with the salt
        //Return the salt and hash in a DTO
        PasswordDTO newHashPassword = new PasswordDTO();

        byte[] SaltBytes = new byte[64];

        var provider = RandomNumberGenerator.Create();
        provider.GetNonZeroBytes(SaltBytes);

        var Salt = Convert.ToBase64String(SaltBytes);

        var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password ?? "", SaltBytes, 10000, HashAlgorithmName.SHA256);
        var Hash = Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(256));

        newHashPassword.Salt = Salt;
        newHashPassword.Hash = Hash;

        return newHashPassword;
    }

    //Help function to vefify the password
    public bool VerifyUserPassword(string? password, string? StoredHash, string? StoredSalt)
    {
        if (StoredSalt == null)
        {
            return false;
        }

        var SaltBytes = Convert.FromBase64String(StoredSalt);
        var rfc2898DerivedBytes = new Rfc2898DeriveBytes(password ?? "", SaltBytes, 10000, HashAlgorithmName.SHA256);

        var newHash = Convert.ToBase64String(rfc2898DerivedBytes.GetBytes(256));

        return newHash == StoredHash;
    }

}


