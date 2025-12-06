namespace OnionVb02.Application.CqrsAndMediatr.Mediatr.Results.AppUserResults
{
    public class GetAppUserQueryResult
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class GetAppUserByIdQueryResult
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }


}
