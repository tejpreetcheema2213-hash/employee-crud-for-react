namespace employee_crud_for_react.Dtos
{
    public class BulkPermissionAssignReponse
    {
        public string Message { get; set; }
        public IList<int> DuplicatedPermissionIds { get; set; }
    }
}
