using System;

namespace SalesSystem.Application.Exceptions;

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException()
        : base("No tenes permisos suficientes para realizar esta accion.")
    {
    }
    
    public  ForbiddenAccessException(string permissionCode) 
        : base($"Acesso denegado. Se require el permiso {permissionCode}")
    {
    }
}