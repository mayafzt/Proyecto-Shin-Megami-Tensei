namespace Shin_Megami_Tensei.Exceptions;

public class InvalidTeamException : Exception
{
    public InvalidTeamException(string message) : base(message)
    { }

    public InvalidTeamException() : base("Archivo de equipos inválido")
    { }
}