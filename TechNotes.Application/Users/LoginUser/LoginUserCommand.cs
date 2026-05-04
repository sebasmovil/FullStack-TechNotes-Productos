using System;

namespace TechNotes.Application.Users.LoginUser;

public class LoginUserCommand : ICommand
{
  public required string Username {get;set;}
  
   public required string Password {get;set;}


}
