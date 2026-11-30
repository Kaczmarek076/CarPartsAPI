using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Model.User
{
    internal class Mechanic : Employee
    {
        List<string> _Authorization; //List of authorization levels for the admin, e.g. "CreatePost", etc.
    }
}
