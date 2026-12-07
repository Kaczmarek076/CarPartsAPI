using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        public Task CreateEmployee(Employee employee);
        public Task UpdateEmployee(Employee employee);
    }
}
