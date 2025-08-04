using AdventureWorks.Services.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AdventureWorks.Services.Entities
{
    public partial class EmployeeService
    {
        protected async Task<List<Employee_ReadOutput_Reports>> GetReportsAsync(Employee obj, CancellationToken token)
        {
            var reports = ctx.Employee.Where(e => e.CurrentFlag);
            reports = (obj.OrganizationNode == null) ?
                reports.Where(e => e.OrganizationLevel == 1) :
                reports.Where(e => obj.OrganizationNode == 
                              e.OrganizationNode.GetAncestor(1));

            return await reports.Select(
                e => new Employee_ReadOutput_Reports
                {
                    EmployeeId = e.BusinessEntityId,
                    FirstName = e.BusinessEntityObject.FirstName,
                    LastName = e.BusinessEntityObject.LastName,
                    JobTitle = e.JobTitle
                }).ToListAsync(token);
        }

        protected async Task<Employee> GetManagerAsync(Employee obj, CancellationToken token)
            => obj.OrganizationNode == null ? null : obj.OrganizationLevel == 1 ?
                await ctx.Employee.FirstOrDefaultAsync(
                    e => e.CurrentFlag && e.OrganizationLevel == null) :
                await ctx.Employee.FirstOrDefaultAsync(
                    e => e.OrganizationNode == obj.OrganizationNode.GetAncestor(1));

        protected async Task UpdateManagerAsync(Employee employee, int? managerId, CancellationToken token)
        {
            if (employee == null) return;
            var curManager = await GetManagerAsync(employee, token);
            if (curManager != null && curManager.BusinessEntityId == managerId)
                return; // no change, nothing to do

            var descendants = await ctx.Employee.Where(
                e => e.OrganizationNode.IsDescendantOf(employee.OrganizationNode)
                  && e.BusinessEntityId != employee.BusinessEntityId)
                .ToListAsync(token);

            if (managerId == null) // top level employee, no manager
            {
                employee.OrganizationNode = null;
                employee.OrganizationLevel = null;
            }
            else
            {
                var manager = await ctx.FindEntityAsync<Employee>(currentErrors, token, managerId);
                var mgrRpts = manager.OrganizationNode == null ?
                    ctx.Employee.Where(e => e.OrganizationLevel == 1) :
                    ctx.Employee.Where(e => e.OrganizationNode.GetAncestor(1) == manager.OrganizationNode);
                var maxNode = await mgrRpts.MaxAsync(e => e.OrganizationNode, token);
                var mgrNode = manager.OrganizationNode ?? HierarchyId.GetRoot();
                var curNode = employee.OrganizationNode;
                employee.OrganizationNode = mgrNode.GetDescendant(maxNode);
                employee.OrganizationLevel = employee.OrganizationNode.GetLevel();

                foreach (var emp in descendants)
                {
                    emp.OrganizationNode = emp.OrganizationNode.GetReparentedValue(curNode, employee.OrganizationNode);
                    emp.OrganizationLevel = emp.OrganizationNode.GetLevel();
                }
            }
        }

        protected async Task UpdateDepartmentAsync(Employee employee, short deptId, byte shiftId, CancellationToken token)
        {
            if (employee == null) return;
            var emplDpt = employee.DepartmentHistoryObjectList.FirstOrDefault(d => d.EndDate == null);
            if (emplDpt != null)
            {
                if (emplDpt.DepartmentId == deptId && emplDpt.ShiftId == shiftId)
                    return; // no change, nothing to do
                // otherwise close the current department record
                emplDpt.EndDate = DateTime.Now;
            }

            var dept = await ctx.FindEntityAsync<Department>(currentErrors, token, deptId);
            var shift = await ctx.FindEntityAsync<Shift>(currentErrors, token, shiftId);
            await ctx.EmployeeDepartmentHistory.AddAsync(new EmployeeDepartmentHistory
            {
                EmployeeObject = employee,
                DepartmentObject = dept,
                ShiftObject = shift,
                StartDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            }, token);
        }

        protected async Task UpdatePayRateAsync(Employee employee, decimal payRate, byte payFrequency, CancellationToken token)
        {
            if (employee == null) return;
            var curPayRate = employee.PayHistoryObjectList
                .OrderByDescending(ph => ph.RateChangeDate).FirstOrDefault();
            if (curPayRate != null && curPayRate.Rate == payRate && curPayRate.PayFrequency == payFrequency)
                return; // no change, nothing to do

            await ctx.EmployeePayHistory.AddAsync(new EmployeePayHistory
            {
                EmployeeObject = employee,
                Rate = payRate,
                PayFrequency = payFrequency,
                RateChangeDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            }, token);
        }

        protected async Task UpdateHomeAddressAsync(BusinessEntity be, int addressId, CancellationToken token)
        {
            if (be == null) return;
            var addressType = await ctx.AddressType.FirstOrDefaultAsync(at => at.Name == "Home", token);
            Address address = await ctx.FindEntityAsync<Address>(currentErrors, token, addressId);

            var beAddress = be.AddressObjectList.FirstOrDefault(a => a.AddressTypeId == addressType.AddressTypeId);
            if (beAddress != null)
                beAddress.AddressObject = address;
            else be.AddressObjectList.Add(new BusinessEntityAddress
            {
                AddressObject = address,
                AddressTypeObject = addressType,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            });
        }

        protected async Task UpdatePhoneNumberAsync(Person person, string phoneNumber, int? phoneNumberTypeId, CancellationToken token)
        {
            if (person == null || phoneNumberTypeId == null ||
                string.IsNullOrEmpty(phoneNumber) ||
                person.PhoneObjectList.Any(p => p.PhoneNumber == phoneNumber &&
                    p.PhoneNumberTypeId == phoneNumberTypeId))
                return;

            var phoneNumberType = await ctx.FindEntityAsync<PhoneNumberType>(
                currentErrors, token, phoneNumberTypeId.Value);
            person.PhoneObjectList.Clear();
            person.PhoneObjectList.Add(new PersonPhone
            {
                PersonObject = person,
                PhoneNumber = phoneNumber,
                PhoneNumberTypeObject = phoneNumberType,
                ModifiedDate = DateTime.Now
            });
        }

        protected async Task AddEmailAddressAsync(Person person, string email, CancellationToken token)
        {
            await ctx.EmailAddress.AddAsync(new EmailAddress
            {
                BusinessEntityObject = person,
                EmailAddress1 = email,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            });
        }

        protected async Task UpdateEmailAddressAsync(Person person, string email, CancellationToken token)
        {
            if (person == null) return;
            var emailAddress = await ctx.EmailAddress
                .FirstOrDefaultAsync(e => e.BusinessEntityId == person.BusinessEntityId, token);
            if (emailAddress != null)
                emailAddress.EmailAddress1 = email;
            else await AddEmailAddressAsync(person, email, token);
        }
    }
}