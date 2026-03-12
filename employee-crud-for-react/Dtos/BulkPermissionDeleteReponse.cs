namespace employee_crud_for_react.Dtos
{
    public class BulkPermissionDeleteReponse
    {
        public string ?Message { get; set; }
        public IList<int> ?NotExistedIds { get; set; }
    }
}
