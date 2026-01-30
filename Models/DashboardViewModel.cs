using System.Collections.Generic;

namespace SSO.Client.HRIS.Models
{
    public class DashboardViewModel
    {
        public string EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public List<ClaimViewModel> Claims { get; set; }
    }
}
