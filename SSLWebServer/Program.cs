using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(443, listenOptions =>
    {
        // 🚨 기존 생성자 대신 최신 Loader 방식을 사용합니다.
        // PFX 파일은 PKCS12 형식이므로 LoadPkcs12FromFile을 호출합니다.
        var certPath = @"C:\Users\Admin\Desktop\SSLServer_Merged.pfx";
        var password = "1234";

        var certificate = X509CertificateLoader.LoadPkcs12FromFile(
            certPath,
            password,
            X509KeyStorageFlags.PersistKeySet // Kestrel에서 안정적인 인증서 유지를 위해 권장되는 플래그입니다[cite: 9].
        );

        listenOptions.UseHttps(certificate);
    });
});

var app = builder.Build();

app.MapGet("/", () => "정상 호스팅 / 인증서 유효 (Modern Loader 적용 완료)");

app.Run();