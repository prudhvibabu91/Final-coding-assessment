using FinalAssessment_EmployeeAPI.Data;
using FinalAssessment_EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalAssessment_EmployeeAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            var existing = await _context.Employees.FindAsync(employee.Id);
            if (existing == null) return false;
            existing.Name = employee.Name;
            existing.Address = employee.Address;
            existing.Salary = employee.Salary;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return false;
            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}