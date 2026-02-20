using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDemo.Persistence.SeedData
{
    public static class UserSeed
    {
        public static readonly List<User> Users = new List<User>
        {
            new User
            {
                Id = AdminConstant.Id,
                NameSurname = AdminConstant.NameSurname,
                UserName = AdminConstant.Username,
                Email = AdminConstant.Email,
                ConcurrencyStamp = AdminConstant.ConcurrencyStamp,
                PasswordHash = AdminConstant.PasswordHash
            }
        };
    }
}
