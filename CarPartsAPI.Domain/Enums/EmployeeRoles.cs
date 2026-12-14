using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Domain.Enums
{
    /// <summary>
    /// The roles an employee can have, which determine what they are allowed to do.
    /// </summary>
    public enum EmployeeRoles
    {
        /// <summary>
        /// Full access, including managing other employees.
        /// </summary>
        admin,

        /// <summary>
        /// Regular access, without permission to manage employees.
        /// </summary>
        standard
    }
}
