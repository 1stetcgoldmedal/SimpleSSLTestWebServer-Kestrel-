using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

// 우리가 발급하고 '해지' 처리한 최종 PFX를 장착하여 443(HTTPS) 포트를 엽니다.
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(443, listenOptions =>
    {
        // 🚨 주의: PFX 경로와 비밀번호를 맞게 수정해 주세요.
        listenOptions.UseHttps(new X509Certificate2(@"C:\Users\Admin\Desktop\SSLServer_Merged.pfx", "1234"));
    });
});

var app = builder.Build();
app.MapGet("/", () => "정상 호스팅 / 인증서 유효");
app.Run();