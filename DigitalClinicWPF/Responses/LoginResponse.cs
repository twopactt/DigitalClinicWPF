namespace DigitalClinicWPF.Responses
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public LoginData Data { get; set; }
    }

    public class LoginData
    {
        public int UserId { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public int? PatientId { get; set; }
    }
}
