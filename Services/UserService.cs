using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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


    internal bool AddUser(CreateAccountDTO userToAdd)
    {
        return true;
    }

}


