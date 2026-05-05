using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
   
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!; // Manager / Developer
    public string PasswordHash { get; set; } = null!;

    public List<TaskItem> Tasks { get; set; } = new();
}

}