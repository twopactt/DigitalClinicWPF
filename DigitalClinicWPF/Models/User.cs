namespace DigitalClinicWPF.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public string FullName => $"{Surname} {Name} {Patronymic ?? ""}".Trim();
        public string Role { get; set; }
        public int? PatientId { get; set; }
    }
}
