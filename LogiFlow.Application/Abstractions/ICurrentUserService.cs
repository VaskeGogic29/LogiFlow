namespace LogiFlow.Application.Abstractions
{
    //ko izvrsava trenutnu operaciju, implementacija u API sloju (cita JWT claim)
    public interface ICurrentUserService
    {
        int? KorisnikId { get; }   // null = neprijavljen korisnik ili sistem (seed)
    }
}
