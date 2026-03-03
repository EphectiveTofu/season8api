using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using season8api.Models;

namespace season8api.Services.Context;

public class DataContext : DbContext
{

    public DataContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<UserModel> UserInfo { get; set; }
    public DbSet<BlogItemModel> BlogInfo { get; set; }

}
