using Microsoft.AspNetCore.Identity;

namespace ProductsAPI.Models
{
    public class AppUser : IdentityUser<int> // Buradaki generic'te tanımlanan <int>, oluşturulacak olan kullanıcının database'de tutulacak olan id türüdür.
    { 
        public string FullName { get; set; } = null!;
        public DateTime DateAdded { get; set; }
    }
}
