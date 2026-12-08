namespace StudentAdmissionManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public int ApplicationCount { get; set; }
        public Models.AdmissionApplication? LatestApplication { get; set; }
    }
}
