using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using season8api.Models.DTO;
using season8api.Services;

namespace season8api.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _data;

        public UserController(UserService dataFromService)
        {
            _data = dataFromService;
        }
  
        //function to add a user to the database, type of CreateAccountDTO
        //this will return a bool once user is added. 
        // public bool AddUser(CreateAccountDTO userToAdd)
        // {
        //     return _data.AddUser(userToAdd);
        // }
    }