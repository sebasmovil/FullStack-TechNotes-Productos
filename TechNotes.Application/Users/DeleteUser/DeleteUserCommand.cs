using System;
using MediatR;

namespace TechNotes.Application.Users.DeleteUser;


public record DeleteUserCommand(string UserId) : IRequest<Result>;