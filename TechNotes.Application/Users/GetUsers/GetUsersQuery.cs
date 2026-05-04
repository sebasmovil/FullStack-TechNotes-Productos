using System;
using MediatR;

namespace TechNotes.Application.Users.GetUsers;

public record GetUsersQuery : IRequest<List<UserDto>>;