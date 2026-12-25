using NEXORA.Domain.Enums;

namespace Nexora.Api.ViewModel.Department;

public class DepartmentWithStatusViewModel:DepartmentViewModel
{
       
        public DepartmentStatusEnum Status { get; set; }
    
}