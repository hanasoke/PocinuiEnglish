using System.ComponentModel.DataAnnotations;

namespace PocinuiEnglish.Models
{
    public class Pendaftaran
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama lengkap wajib diisi")]
        [StringLength(100)]
        public string NamaLengkap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nomor WhatsApp wajib diisi")]
        [Phone(ErrorMessage = "Nomor telepon tidak valid")]
        public string NomorTelepon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Jenjang pendidikan wajib dipilih")]
        public string JenjangPendidikan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Program kursus wajib dipilih")]
        public string ProgramKursus { get; set; } = string.Empty;

        public DateTime TanggalPendaftara { get; set; }
            = DateTime.Now;

    }
}
