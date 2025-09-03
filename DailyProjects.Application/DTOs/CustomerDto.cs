using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyProjects.Application.DTOs
{
    public record CustomerDto(int Id, string Name, string Email, bool IsActive);
}
