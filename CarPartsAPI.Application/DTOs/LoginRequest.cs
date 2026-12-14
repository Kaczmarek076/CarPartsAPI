using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Contains the credentials submitted by a user when logging in.
    /// </summary>
    /// <param name="Username">The username used to authenticate.</param>
    /// <param name="Password">The password used to authenticate.</param>
    public record LoginRequest(string Username, string Password);

}
