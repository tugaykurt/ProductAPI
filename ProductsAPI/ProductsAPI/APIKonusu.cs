namespace ProductsAPI
{
    public class APIKonusu
    {
        // ************************* Wep API ****************************
        // ASP.NET Core Web API, Microsoft tarafından geliştirilen, tarayıcılar, mobil cihazlar ve masaüstü uygulamalar için HTTP tabanlı RESTful servisler oluşturmaya yarayan açık kaynaklı, yüksek performanslı ve platformlar arası (Windows, Linux, macOS) bir çerçevedir. Veri alışverişi (genellikle JSON) ve modern, ölçeklenebilir arka uç hizmetleri geliştirmek için kullanılır.

        /* ASP.NET Core Web API'nin Temel Özellikleri ve Avantajları:
         * Platformlar Arası Destek: Windows, Linux ve macOS üzerinde çalışabilir, bu da Docker gibi konteyner teknolojileriyle uyumlu olmasını sağlar.
         * RESTful Servisler: HTTP protokolü üzerinden GET, POST, PUT, DELETE gibi metotlarla kaynak yönetimi sağlayan güvenli ve hızlı servisler geliştirilmesine olanak tanır.
         * Minimal API ve Denetleyiciler: İstekleri işlemek için ControllerBase sınıfından türeyen denetleyiciler (Controllers) veya daha hafif yapıdaki Minimal API'ler kullanılabilir.
         * Yüksek Performans: .NET Core tabanlı yapısı sayesinde hızlıdır ve ölçeklenebilir.
         * Modern İstemci Uyumu: React, Angular, Vue gibi ön uç (frontend) çerçevelerinin yanı sıra mobil uygulamalarla merkezi bir arka uç üzerinden veri alışverişi sağlar.
         */

        /* Ne Zaman Kullanılır?
         * Mobil veya web uygulamaları için bir arka uç (backend) API'sine ihtiyaç duyulduğunda.
         * Veri paylaşımı ve servis odaklı mimariler (SOA) oluştururken.
         * Performansın ve platform bağımsızlığının önemli olduğu projelerde.
         */

        // İlk olarak oluşturacağımız API servisini test edebilmek için bir görüntüleme aracına ihtiyacımız var. .NET 9 ile birlikte Microsoft, Swagger (Swashbuckle) yerine kendi geliştirdiği daha hafif ve performanslı olan Microsoft.AspNetCore.OpenApi kütüphanesini ön plana çıkarmaya başladı. 
        // Swagger kurulumu yaptığımızda uygulama versiyon ve type hatası veriyor. O yüzden OpenApi kullanmak daha güvenli.
        // İlk olarak projeye Microsoft.AspNetCore.OpenApi kurmamız gerekli. Kurduktan sonra IoC container'a gelip ilk olarak service collection'a builder.Services.AddOpenApi(); kaydını oluşturmamız gerekli. Daha sonra service provider'a gelerek, app.MapOpenApi(); middleware'ini tanımlamamız gerekli. 
        // Tabi sadece OpenApi yeterli değil. Bir görüntüleme aracına ihtiyacımız var. Bunu içinde Scalar.AspNetCore kütühanesini kuracağız. Daha sonra da service provider'a gelerek app.MapOpenApi(); middleware'inin altına app.MapScalarApiReference(); middleware'ini tanımlayacağız. 
        // Projeyi ayağa kaldırdığımızda url/scalar olarak görüntüleme yapabiliriz.
        // OpenApi projedeki contoller ve action'ları json verisi olarak tutan bir eklentidir.
        // Scalar ise OpenApi'ın json türünde tuttuğu verileri görüntüleyen araçtır.

        // Artık bir controller oluşturalım. MVC controller ile API controller arasında belli farklar var. API controller ControllerBase class'ından türer. Ayrıca bu controller'ın bir API controller olduğunuda[ApiController] attribute'ü ile belirtmemiz gerekli. Birde bir route tanımlamamız gerekli. Yani, oluşturulan controller'a gidecek olan route bilgisini vermemiz gerekli. Onuda [route("api/[controller]/[action]")] attribute'ü ile tanımlarız.
        // Api controller'ların action metotlarının ismi önemli değildir. Gelen request'in tipi önemlidir. Yani bir Get requestine cevap veren bir action metodu, [HttpGet] Http protokolüne sahiptir. Bir Api projesinde Http protokolleri çok büyük bir öneme sahiptir.   
        // ProductsController'a git...

        // Bir Api'dan gönderilen status code'ları bu servise bağlı olan uygulamanın frontend geliştiricisine gönderilmiş olur. Örneğin; 201 code'u gönderildi ve bunu gören frontend geliştiricisi bir ekleme işleminin gerçekleştiğini görürür ve ona göre bir sayfa dizayn eder. 

        // MVC projeleride, entity içerisindeki kullanıcın görmemesi gereken property'leri ayrımak için view model'leri kullanıyorduk. Bunun API projelerindeki karşılığı DTO(Data Transfer Object)'dur. Yani burada create, update, get işlemi yaparken admin kullanıcısı değilse IsActive property'sini görmemesi gerekli. Bu yüzden harici bir model, yani DTO kullanmamız gerekli. DTO klasörü altındaki ProductDTO.cs dosyasına git...

        // Daha sonrada, oluşturduğumuz DTO'yu action metotlarımızdaki model'lere Select() metodu aracılığıyla ekleyelim. 

        // Daha sonra projeye Identity kütühanesini kurup, IdentityUser ve IdentityRole entity'lerinin genişletilmiş modellerini oluşturalım(AppUser - AppRole). Burada Identity kurulumunu ayrı bir context class'ında da oluşturabiliriz. Veya mevcut context class'ını da değiştirebiliriz.

        // Daha sonra kullanıcı kaydı yapalım. Bunun için kullanıcı bilgilerini almamızı sağlayacak DTO'yu oluşturalım. Daha sonrada UsersController'ı oluşturalım.

        // Bir API'dan gönderilen hatalar veya koyulan zorunluluklar veya filtreler, Bu API'ı bağlı olan projenin Frontend geliştiricisine gönderilir. Frontend geliştiriciside bu durumlara uygun bir ön yapı geliştirir. 

        // ******************** Json Wep Token ************************
        // ASP.NET Core'da kullanılan JSON Web Token (JWT), sunucu ve istemci arasında güvenli bir şekilde kullanıcı kimlik bilgilerini (kullanıcı adı, roller vb.) taşıyan açık standart bir şifrelenmiş jetondur. Genellikle Web API'lerde kimlik doğrulama (Authentication) ve yetkilendirme (Authorization) amacıyla kullanılır.
        /* JWT Neden Kullanılır?
         * Durumsuz (Stateless) Yapı: Geleneksel oturum (session) yöntemlerinin aksine, sunucu tarafında kullanıcının giriş yaptığına dair bilgi tutulmaz. İstemci, API'ye her istek attığında bu token'ı başlıkta (header) gönderir ve sunucu token'ı doğrular.
         * Ölçeklenebilirlik: Sunucu belleğinde session verisi tutulmadığı için sunucu yükü azalır ve çok sunuculu sistemlerde (Load Balancer) oldukça avantajlıdır.
         */

        /* Yapısı Nasıldır?
         * Bir JWT token noktalarla ayrılmış üç temel bölümden oluşur:
         * 1. Header (Başlık): Token türünü ve kullanılan şifreleme algoritmasını (örn. HMAC SHA256) belirtir.
         * 2. Payload (Yük): Kullanıcı rolleri, ID'si, token'ın son kullanma tarihi gibi bilgilerin (Claims) bulunduğu JSON verisidir.
         * 3. Signature (İmza): Header ve Payload'ın sunucudaki gizli bir anahtar (Secret Key) ile şifrelenmesiyle oluşur. Token'ın değiştirilip değiştirilmediğini doğrular.
         */

        /* ASP.NET Core ile Çalışma Mantığı
         * Giriş (Login): Kullanıcı adı ve şifresi doğrulanır.
         * Üretim: ASP.NET Core üzerinde çalışan JwtSecurityTokenHandler sınıfı ile kullanıcıya özel bir token oluşturulup istemciye gönderilir.
         * İstek (Request): İstemci, sunucudan korumalı bir sayfaya veya veriye ulaşmak istediğinde bu token'ı Authorization: Bearer  başlığıyla gönderir.
         * Doğrulama: Sunucu, gizli anahtarı kullanarak token'ın geçerli olup olmadığını ve süresinin bitip bitmediğini kontrol eder. Doğrulama başarılıysa kaynaklara erişim izni verilir.
         */

        // ==================================================================================
        // JWT (JSON WEB TOKEN) NEREDE TUTULUR? (MİMARİ ÖZET)
        // ==================================================================================

        // 1. TARAYICI (İSTEMCİ) TARAFINDA: -> [ KESİNLİKLE TUTULUR ]
        // ----------------------------------------------------------------------------------
        // * Kullanıcı giriş yaptıktan sonra API bu token'ı tarayıcıya (istemciye) gönderir.
        // * İstemci, API'ye yapacağı sonraki tüm isteklerde bu token'ı sunucuya iletmek zorundadır.
        // * Tarayıcıda saklamak için iki popüler yöntem vardır:
        //   a) LocalStorage / SessionStorage: JavaScript ile erişilebilir, XSS saldırılarına açıktır.
        //   b) HttpOnly Cookie: En güvenli yöntemdir. JavaScript erişemez, tarayıcı isteklerde otomatik gönderir.

        // 2. SUNUCU (SERVER MEMORY) TARAFINDA: -> [ TUTULMAZ ]
        // ----------------------------------------------------------------------------------
        // * Geleneksel Session (oturum) mantığından en büyük farkı burasıdır.
        // * Sunucu, üretilen token'ları RAM belleğinde veya bir session havuzunda saklamaz.
        // * Sunucu sadece token'ı şifrelemek ve doğrulamak için kullanılan "Secret Key" (Gizli Anahtar) bilgisini tutar.
        // * İstek geldiğinde, sunucu token'ı matematiksel olarak doğrular (Kendi gizli anahtarıyla imza kontrolü yapar).
        // * Bu durumsuz (stateless) yapı sayesinde sunucu yükü azalır ve sistem kolayca ölçeklenir.

        // 3. VERİ TABANI (DATABASE) TARAFINDA: -> [ NORMALDE TUTULMAZ - İSTİSNALAR HARİÇ ]
        // ----------------------------------------------------------------------------------
        // * Standart JWT akışında token veri tabanına yazılmaz; doğrulamak için DB'ye sorgu atılmaz.
        // * Ancak gerçek dünya senaryolarında şu iki durum için veri tabanı kullanılır:
        //   a) Refresh Token: Kısa ömürlü JWT'lerin (örn: 15 dk) süresi bittiğinde, kullanıcının tekrar şifre girmeden yeni token almasını sağlayan uzun ömürlü sistemdir. Bu bilgi DB'de saklanır.
        //   b) Kara Liste (Blacklist): Kullanıcı çıkış (Logout) yaptığında, süresi henüz dolmamış token'ı geçersiz kılmak için o token bilgisi geçici olarak veri tabanındaki kara listeye kaydedilir.

        // İlk olarak bu token'ı üretebilmek için bazı kütüphaneleri kurmamız gerekli. Bunlar:
        // 1. System.IdentityModel.Tokens.Jwt
        // 2. Microsoft.AspNetCore.Authentication.JwtBearer
        // Kütüphaneleri.

        // Daha sonrada token bilgimizi oluşturalım.

        /*
        using System;
        using System.IdentityModel.Tokens.Jwt;
        using System.Security.Claims;
        using System.Text;
        using Microsoft.IdentityModel.Tokens;

        /// <summary>
        /// Kullanıcı bilgileri (AppUser) doğrultusunda 1 gün geçerli bir JWT (JSON Web Token) üretir.
        /// </summary>
        /// <param name="user">Token içerisine bilgileri gömülecek olan kullanıcı nesnesi</param>
        /// <returns>String formatında şifrelenmiş JWT token'ı döner</returns>
        private string GenerateJWT(AppUser user)
        {
        // 1. Adım: JWT işlemlerini yönetecek olan ana sınıftan bir örnek (instance) oluşturuyoruz.
        // Bu sınıf, token oluşturma (Create) ve string'e çevirme (Write) işlemlerini üstlenir.
        var tokenHandler = new JwtSecurityTokenHandler();

        // 2. Adım: 'appsettings.json' içerisindeki gizli anahtarımızı (Secret Key) çekiyoruz. Tabi bunun için Configuration'ın instance'ına ihtiyacımız var. IoC container'dan IConfiguration'ın instance'ını inject etmemiz gerekiyor. 
        // Şifreleme algoritmalarının anlayabilmesi için bu string anahtarı 'byte dizisine' (byte[]) çeviriyoruz.
        // Eğer appsettings'te bu değer bulunamazsa çökmesini engellemek için '?? ""' ile boş string atıyoruz.
        var key = Encoding.ASCII.GetBytes(_configuration.GetSection("AppSettings:Secret").Value ?? "");

        // 3. Adım: Oluşturulacak olan Token'ın tüm özelliklerini (kimlik bilgileri, geçerlilik süresi, imza yöntemi vb.)
        // tek bir çatı altında topladığımız 'tanımlayıcı' (descriptor) nesnesini hazırlıyoruz.
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            // 3a. Subject (Hak Sahibi/Kimlik Bilgileri): Token'ı taşıyan kişinin kim olduğunu belirten 'Claim' listesi.
            // Claim'ler, key-value (anahtar-değer) çiftleri olarak kullanıcının taşınabilir pasaport bilgileridir.
            Subject = new ClaimsIdentity(
                new Claim[]
                {
                    // Kullanıcının benzersiz ID'sini 'NameIdentifier' (Genelde 'sub' olarak geçer) claim'i olarak ekliyoruz.
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                
                    // Kullanıcının kullanıcı adını 'Name' (Genelde 'unique_name' olarak geçer) claim'i olarak ekliyoruz. Null ise boş string geçiyoruz.
                    new Claim(ClaimTypes.Name, user.UserName ?? "")
                }
            ),

            // 3b. Expires (Son Kullanma Tarihi): Token'ın üretildikten ne kadar süre sonra geçerliliğini yitireceğini seçiyoruz.
            // Sunucu saat farklılıklarından etkilenmemek için her zaman 'UtcNow' (Evrensel Zaman) kullanmak ve burada 1 gün eklemek en doğrusudur.
            Expires = DateTime.UtcNow.AddDays(1),

            // 3c. SigningCredentials (İmzalama Kimlik Bilgileri): Token'ın sunucu tarafından doğrulanabilmesi ve değiştirilmediğinden emin olunması için,
            // yukarıda byte dizisine çevirdiğimiz 'key' ile simetrik bir şifreleme anahtarı oluşturup, bunu HmacSha256 algoritmasıyla imzalıyoruz.
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), 
                SecurityAlgorithms.HmacSha256Signature
            ),
            // Issuer(çıkaran) ile de api'yi çıkaran firmayı/kişiyi tanımlıyoruz.
            Issuer = "tugaykurt.com" 
        };

        // 4. Adım: Yukarıda hazırladığımız 'tokenDescriptor' (şablon) kurallarına uygun olarak 
        // ham, henüz şifrelenmemiş bir 'JwtSecurityToken' nesnesi üretiyoruz.
        var token = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);

        // 5. Adım: Üretilen bu ham token nesnesini, istemcinin (Frontend/Postman vs.) okuyabileceği ve
        // HTTP Header (Bearer Token) olarak gönderebileceği 'AAA.BBB.CCC' formatındaki string haline getirip geriye dönüyoruz.
        return tokenHandler.WriteToken(token);
    }
        // UsersController altındaki GenerateJWT metoduna git...
    */

        // Yukarıda bir token oluşturup bu token'ı frontend geliştiricinin görmesi için string'e çevirip döndürdük. Ancak bu login işleminde bu token'ı onaylama işlemini gerçekleştirmedik.

        // ************************************************************************

        // ************************ JWT Verification ***************************
        // İlk olarak projede Authentication işlemlerini gerçekleştirmek için program.cs'e  AddAuthentication() middleware'ini ekleyelim.

        // Daha sonrada servise collection'a gelerek AddAuthentication() kaydını gerçekleştirelim.

        /*
        using Microsoft.AspNetCore.Authentication.JwtBearer;
        using Microsoft.IdentityModel.Tokens;
        using System.Text;

        // 1. Adım: Uygulamaya Kimlik Doğrulama (Authentication) servislerini ekliyoruz.
        // Lambda ifadesi (x => ...) ile varsayılan kimlik doğrulama şemalarını yapılandırıyoruz.
        builder.Services.AddAuthentication(x =>
        {
            // Uygulamanın gelen isteklerde varsayılan olarak JWT Bearer şemasını kontrol etmesini söylüyoruz.
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    
            // Kullanıcı yetkisiz bir istekte bulunduğunda (401 Unauthorized), ona meydan okuma (Challenge)
            // yani giriş yapma çağrısı olarak yine JWT Bearer şemasının kurallarını işletmesini söylüyoruz.
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        // 2. Adım: Belirlediğimiz JWT Bearer şemasına ait teknik doğrulama parametrelerini (kurallarını) tanımlıyoruz.
        .AddJwtBearer(x =>
        {
            // Güvenlik (HTTPS) zorunluluğunu geliştirme (development) ortamında kolaylık olsun diye kapatıyoruz.
            // Canlıya (Production) çıkarken bunun 'true' olması güvenlik açısından önemlidir.
            x.RequireHttpsMetadata = false;
    
            // Gelen token'ların hangi kriterlere göre geçerli sayılacağını belirten parametreleri hazırlıyoruz.
            x.TokenValidationParameters = new TokenValidationParameters
            {
                // Token'ı dağıtan yayıncının (Issuer) kontrol edilip edilmeyeceğini belirler. false ise doğrulamaz.
                ValidateIssuer = false,
        
                // Üstteki 'ValidateIssuer' true olsaydı, token'ı üreten yerin tam olarak bu string olması gerekecekti.
                ValidIssuer = "tugaykurt.com",
        
                // Token'ın hangi hedef kitle/istemci (Audience) için üretildiğinin kontrol edilip edilmeyeceğini belirler.
                ValidateAudience = false,
        
                // Üstteki 'ValidateAudience' true olsaydı, token içindeki audience değerinin bu olması gerekecekti.
                ValidAudience = "",
        
                // Birden fazla geçerli hedef kitle/istemci tanımlamak için kullanılır (ValidateAudience true ise tetiklenir).
                ValidAudiences = new string[] { "a", "b" },
        
                // Token'ın arkasındaki imzanın (Key) sunucu tarafından doğrulanıp doğrulanmayacağını seçer.
                // Güvenliğin en kritik noktasıdır; token'ın manipüle edilmediğini bu doğrulamayla anlarız.
                ValidateIssuerSigningKey = true,
        
                // Token'ı imzalarken (üretirken) kullandığımız gizli anahtarın aynısını buraya da veriyoruz ki
                // gelen token'ın şifresini çözüp doğruluğunu onaylayabilsin.
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration.GetSection("AppSettings:Secret").Value ?? "")),
        
                // Token'ın ömrünün (Expires süresinin) dolup dolmadığını kontrol eder.
                // Süresi bitmiş token'ların sisteme girişini otomatik olarak engeller.
                ValidateLifetime = true,
            };
        });
     */
        // Program.cs dosyasına git...

        //**********************************************************************


        // Artık API'ımızı bir frontend uygulamasına bağlayıp test edilim. Bunun için bir java script uygulaması yazalım. Java script'te bir API'a bağlanmak için fetch() metodunu kullanmamız gerekli (fetch("https:///localhost:7078/api/Products/GetProducts");).
        // Bir js projesinden bir api'a request yapıldığında gereken bilgiler(örn: token, username, password gibi) giden request'in fetch metodunun 2. parametresinden yani host ve port parametresinden sonra, headers, metod ve body'sinde gönderilir. Token'lar headers(Authorization: Bearer("token")) içerisinden gönderilir. metod: istek atılan action'ın Http protokolü. body'de ise diğer bilgiler gider.

        // Bu projeyi api'a bağlayabiliriz ancak hangi uygulamaların bu API'a bağlanabileceğini Cors'lar aracılığı ile belirtmemiz gerekiyor. Aksi taktirde uygulamalar bu api'da işlem yapamaz.

        // Not: oluşturduğumuz js projesini bir server tabanlı çalıştırmamız gerekli. Bunun için vs code'da live server eklentisini kullanabiliriz. Ancak bu eklenti, visual studio'da yok. Bunun için bilgisayarımızda node.js kurulu ise terminale "npx server" komutu ile bir lokal server oluşturabiliriz. 

        // ************************** Enable Cors ****************************

        // ASP.NET Core CORS (Cross-Origin Resource Sharing), tarayıcıların "Aynı Kaynak İlkesi" (Same-Origin Policy) güvenlik kısıtlamasını esneterek, farklı alan adlarından (domain) sunucunuzdaki API'lere güvenli bir şekilde veri istekleri yapılmasına olanak tanıyan bir mekanizmadır.

        /* CORS Neden Gereklidir?
         * Güvenlik Kısıtı: Varsayılan olarak tarayıcılar, bir web sitesinde çalışan JavaScript kodlarının başka bir alan adına (örneğin: siteA.com'un, ://siteb.com'ye) doğrudan istek atmasını engeller.
         * İzin Verme: Modern mimarilerde (Angular, React, Vue.js vb.) ön yüz (front-end) ile arka yüz (back-end) genellikle farklı portlarda veya domainlerde çalışır. CORS sayesinde ASP.NET Core API'nize "hangi kaynakların, hangi yöntemlerle ve hangi başlıklarla (header)" erişebileceğini belirtirsiniz.
         */

        /* ASP.NET Core'da CORS Nasıl Kurulur?
          ASP.NET Core projelerinde CORS, Program.cs dosyası içerisinde Middleware (Ara Yazılım) olarak yapılandırılır.  
          1. Servisleri Ekleme: Uygulama başlarken CORS servisini projeye dahil edin.
          2. Politika Belirleme: İzin verilecek adresleri ve kuralları (metotlar, header'lar) tanımlayın.
          3. Middleware'i Aktif Etme: İlgili pipeline içerisine CORS kullanımını ekleyin.
          Örnek bir temel kullanım şu şekildedir:
          
          var builder = WebApplication.CreateBuilder(args);

          // 1. CORS Servisini Ekleme
          builder.Services.AddCors(options =>
          {
             options.AddPolicy("OzelPolitika", policy =>
             {
                policy.WithOrigins("https://orneksite.com", "http://localhost:3000") // İzin verilen domainler
                      .AllowAnyMethod() // GET, POST, PUT, DELETE vb. tüm metotlara izin ver
                      .AllowAnyHeader(); // Tüm HTTP başlıklarına izin ver
             });
          });

          var app = builder.Build();

          // 2. CORS Middleware'ini Aktif Etme
          app.UseCors("OzelPolitika");

          app.UseRouting();
          app.MapControllers();
          app.Run();
         */

        /* Gelişmiş Kullanım Senaryoları ve Dikkat Edilmesi Gerekenler
         * Her Şeye İzin Verme (AllowAnyOrigin): Geliştirme (development) aşamasında kolaylık sağlaması için policy.AllowAnyOrigin() kullanılarak her yerden gelen isteklere izin verilebilir. Ancak bu yöntem güvenlik zafiyeti yaratabileceğinden canlı (production) ortamlarda önerilmez.
         * Controller Bazlı Kontrol: Eğer tüm API'nize değil de belirli controller veya action metotlarına özel CORS uygulamak istiyorsanız [EnableCors("PolitikaAdi")] attribute'ünü kullanabilirsiniz.
         * CORS Bir Güvenlik Özelliği Değildir: CORS, tarayıcı tarafından uygulanan bir kuraldır. İstek istemci (tarayıcı) tarafından engellense bile API'nize Postman veya cURL gibi araçlarla yapılan doğrudan istekler sunucuya ulaşır ve işlenir.
         * UseCors() middleware'i UseStaticFiles middleware'inin ve UseAuthentication() middleware'inden altında olması gerekli.
         */

        // Cors hakkında daha fazla bilgi https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0 adresinde mevcut.

        //**********************************************************************

        // ************* Asp.Net Uygulamasından API'a bağlantı ************

        /*
            public async Task<IActionResult> Index()
            {
              // API'den gelecek ürün verilerini hafızada tutabilmek için boş bir liste oluşturuyoruz.
            // ProductDTO, API ile bu proje arasında veri taşımak için kullanılan hafif bir sınıftır.
            var products = new List<ProductDTO>();

            // HttpClient: Dış dünyadaki API'lere HTTP istekleri (GET, POST vb.) atmamızı sağlayan sınıftır.
            // using bloğu: İşlem bittiğinde httpClient nesnesinin hafızadan (network soketlerinden) düzgünce temizlenmesini sağlar.
            using (var httpClient = new HttpClient())
            {
                // GetAsync: Belirtilen URL'deki API adresine asenkron bir HTTP GET isteği gönderir.
                // await: API'den yanıt gelene kadar bu satırda asenkron olarak beklenir, bu sırada sunucu kilitlenmez.
                // Gelen yanıt (durum kodları, başlıklar vb.) 'response' değişkenine aktarılır ve işi bitince temizlenir.
                using (var response = await httpClient.GetAsync("https://localhost:7078/api/products/getproducts"))
                {
                    // API'den gelen içeriği (JSON formatındaki ham metni) string (düz metin) olarak okur.
                    string apiResponse = await response.Content.ReadAsStringAsync();

                    // JsonSerializer.Deserialize: API'den gelen düz JSON metnini alır ve
                    // C# dilinin anlayacağı 'List<ProductDTO>' nesnesine (koleksiyonuna) dönüştürür.
                    products = JsonSerializer.Deserialize<List<ProductDTO>>(apiResponse);
                }
            }

            // API'den başarıyla çekilen ve C# listesine çevrilen ürün verilerini,
            // ekranda gösterilmesi için View (HTML) sayfasına model olarak gönderir.
            return View(products);

            // Bu işlemde api'dan gelen veriler eğer tam olarak gelmiyorsa, yani veri geliyor ama doğru gelmiyorsa(örn: price 0 değerinde geliyor), O zaman asp.net uygulamasındaki DTO modeli ile api'daki DTO modelinin property isimleri bir bir'leri ile uyuşmuyordur(Not: api'dan gelen property isimleri küçük harf ile gelir. Çünkü json formattadır). Bunun için asp.net uygulamasındaki DTO'nun property'lerinin üzerine [JsonPropertyName("id")] attributü'nü kullanabiliriz.  
        }

        // Aşağıdaki ise bu işlemin tam tersi olan serialize işlemidir.


        public async Task<IActionResult> CreateProduct()
        {
            // 1. API'ye göndermek istediğimiz C# nesnesini (ProductDTO) oluşturuyoruz.
            var newProduct = new ProductDTO
            {
                Id = 5,
                Name = "Oyuncu Kulaklığı",
                Price = 1500
            };

            // 2. SERIALIZATION (Serileştirme) İŞLEMİ:
            // Elimizdeki C# nesnesini, API'nin anlayacağı düz JSON metnine dönüştürüyoruz.
            // Bu işlem sonucunda 'jsonProduct' değişkeninin içi aynen şöyle olur: 
            // "{"Id":5,"Name":"Oyuncu Kulaklığı","Price":1500}"
            string jsonProduct = JsonSerializer.Serialize(newProduct);

            // 3. HTTP İstemcisini hazırlıyoruz.
            using (var httpClient = new HttpClient())
            {
                // API'ye göndereceğimiz içeriği (StringContent) paketliyoruz.
                // Bu pakete JSON metnimizi ekliyoruz, karakter kodlamasını (UTF-8) 
                // ve verinin bir JSON formatı olduğunu (application/json) belirtiyoruz.
                var content = new StringContent(jsonProduct, Encoding.UTF8, "application/json");

                // PostAsync: Belirtilen API adresine asenkron bir HTTP POST isteği atar ve paketi gönderir.
                using (var response = await httpClient.PostAsync("https://localhost:7078/api/products/addproduct", content))
                {
                    // Eğer API isteği başarıyla aldıysa ve işlem tamamlandıysa (HTTP 200-299 arası)
                    if (response.IsSuccessStatusCode)
                    {
                        // Kullanıcıyı ürünlerin listelendiği Index sayfasına yönlendir.
                        return RedirectToAction("Index");
                    }
                }
            }

            // Eğer bir şeyler ters gittiyse hata sayfasına veya başka bir yere yönlendirilebilir.
            return View("Error");
        }
         */





    }
}
