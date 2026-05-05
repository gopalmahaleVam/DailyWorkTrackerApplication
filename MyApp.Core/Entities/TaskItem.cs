using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public int EstimatedHours { get; set; } = 6;
    public string Status { get; set; } = "Pending";

    public int AssignedToUserId { get; set; }
    public User AssignedTo { get; set; } = null!;
}

}