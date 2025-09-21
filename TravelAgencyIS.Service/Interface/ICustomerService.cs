using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Service.Interface
{
    public interface ICustomerService
    {
        Customer? GetById(string id);
    }
}
