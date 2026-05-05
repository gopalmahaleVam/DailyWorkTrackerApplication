using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    
public class TimeEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TaskItemId { get; set; }
    public DateTime Date { get; set; }
    public int HoursWorked { get; set; } // max 6
    public string Comments { get; set; } = null!;

    public User User { get; set; } = null!;
    public TaskItem TaskItem { get; set; } = null!;
}

}