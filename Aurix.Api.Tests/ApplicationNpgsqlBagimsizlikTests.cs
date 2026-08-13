using System.Reflection;
using System.Xml.Linq;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Rules;

namespace Aurix.Api.Tests;

/// <summary>
/// Application katmanı Npgsql/PostgreSQL data-access sızıntısı olmamalı (Clean Architecture).
/// </summary>
public class ApplicationNpgsqlBagimsizlikTests
{

    [Fact]
    public void Application_assembly_Npgsql_referansi_yok()
    {
        var uygulama = typeof(IFirmaDbBaglantiFabrikasi).Assembly;
        var npgsql = uygulama.GetReferencedAssemblies()
            .Any(a => a.Name is "Npgsql" or "Npgsql.EntityFrameworkCore.PostgreSQL");
        Assert.False(npgsql);
    }

    [Fact]
    public void Application_csproj_direct_Npgsql_PackageReference_yok()
    {
        var kok = BulRepoKok();
        var csproj = Path.Combine(kok, "Aurix.Application", "Aurix.Application.csproj");
        Assert.True(File.Exists(csproj), csproj);
        var xml = XDocument.Load(csproj);
        var paketler = xml.Descendants("PackageReference")
            .Select(e => (string?)e.Attribute("Include"))
            .Where(n => n is not null)
            .ToList();
        Assert.DoesNotContain(paketler, p =>
            p!.StartsWith("Npgsql", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Application_Infrastructure_project_reference_yok()
    {
        var kok = BulRepoKok();
        var csproj = Path.Combine(kok, "Aurix.Application", "Aurix.Application.csproj");
        var xml = XDocument.Load(csproj);
        var refs = xml.Descendants("ProjectReference")
            .Select(e => (string?)e.Attribute("Include") ?? "")
            .ToList();
        Assert.DoesNotContain(refs, r =>
            r.Contains("Infrastructure", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(refs, r => r.Contains("Aurix.Domain", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Application_kaynaklarinda_Npgsql_tipleri_yok()
    {
        var kok = BulRepoKok();
        var klasor = Path.Combine(kok, "Aurix.Application");
        string[] yasak =
        [
            "using Npgsql",
            "NpgsqlConnection",
            "NpgsqlCommand",
            "NpgsqlParameter",
            "NpgsqlDataReader",
            "NpgsqlException",
            "PostgresException",
            "NpgsqlDbType",
            "NpgsqlTransaction",
            "23505",
            "23503"
        ];

        var ihlaller = Directory.EnumerateFiles(klasor, "*.cs", SearchOption.AllDirectories)
            .Where(f =>
            {
                var metin = File.ReadAllText(f);
                return yasak.Any(y => metin.Contains(y, StringComparison.Ordinal));
            })
            .Select(Path.GetFileName)
            .ToList();
        Assert.True(ihlaller.Count == 0, "Npgsql sızıntısı: " + string.Join(", ", ihlaller));
    }

    [Fact]
    public void Application_kaynaklarinda_ham_SQL_yok()
    {
        var kok = BulRepoKok();
        var klasor = Path.Combine(kok, "Aurix.Application");
        // Gerçek SQL stringleri (Aurix Infrastructure stili: "Tablo" / FROM ")
        var ihlaller = Directory.EnumerateFiles(klasor, "*.cs", SearchOption.AllDirectories)
            .Where(f =>
            {
                var metin = File.ReadAllText(f);
                return metin.Contains("FROM \"", StringComparison.Ordinal)
                       || metin.Contains("INTO \"", StringComparison.Ordinal)
                       || metin.Contains("UPDATE \"", StringComparison.Ordinal)
                       || metin.Contains("DELETE FROM \"", StringComparison.Ordinal);
            })
            .Select(Path.GetFileName)
            .ToList();
        Assert.True(ihlaller.Count == 0, "Ham SQL Application'da: " + string.Join(", ", ihlaller));
    }

    [Fact]
    public void Application_UrunYonetim_DB_mesaj_sniffing_yok()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(kok, "Aurix.Application", "Services", "UrunYonetimServisi.cs");
        var metin = File.ReadAllText(yol);
        Assert.DoesNotContain("BarkodCakismasiMi", metin);
        Assert.DoesNotContain("duplicate key", metin, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("unique constraint", metin, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("IX_UrunBarkod", metin);
        Assert.Contains("BarkodTekrarMesaji", metin);
    }

    [Fact]
    public void Infrastructure_barkod_unique_domain_exceptiona_cevrilir_kurali()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(kok, "Aurix.Infrastructure", "Data", "UrunRepository.cs");
        var metin = File.ReadAllText(yol);
        Assert.Contains("PostgresErrorCodes.UniqueViolation", metin);
        Assert.Contains("UrunKurallari.BarkodTekrarMesaji", metin);
    }

    [Fact]
    public void Infrastructure_Npgsql_kullanmaya_devam_eder()
    {
        var infra = typeof(Aurix.Infrastructure.Data.FirmaDbBaglantiFabrikasi).Assembly;
        Assert.Contains(infra.GetReferencedAssemblies(), a => a.Name == "Npgsql");
    }

    [Fact]
    public void Domain_Npgsql_bagimsiz()
    {
        var domain = typeof(Cari).Assembly;
        Assert.DoesNotContain(domain.GetReferencedAssemblies(), a =>
            a.Name is "Npgsql" or "Npgsql.EntityFrameworkCore.PostgreSQL");
    }

    [Fact]
    public void Baglanti_fabrika_arayuzu_DbConnection_doner()
    {
        var metot = typeof(IFirmaDbBaglantiFabrikasi)
            .GetMethod(nameof(IFirmaDbBaglantiFabrikasi.AcTenantAsync));
        Assert.NotNull(metot);
        Assert.Equal(typeof(Task<System.Data.Common.DbConnection>), metot!.ReturnType);
    }

    [Fact]
    public void Repository_interface_Application_da_Npgsql_parametre_yok()
    {
        var tip = typeof(IUrunRepository);
        foreach (var m in tip.GetMethods())
        {
            foreach (var p in m.GetParameters())
            {
                Assert.False(
                    p.ParameterType.FullName?.Contains("Npgsql", StringComparison.Ordinal) == true,
                    $"{m.Name} Npgsql parametre taşıyor");
            }
        }
    }

    [Fact]
    public void Barkod_tekrar_mesaji_domain_sabiti()
    {
        Assert.Equal("Bu barkod başka bir üründe kullanılıyor.", UrunKurallari.BarkodTekrarMesaji);
    }

    [Fact]
    public void Domain_csproj_ve_kaynak_Npgsql_yok()
    {
        var kok = BulRepoKok();
        var csproj = Path.Combine(kok, "Aurix.Domain", "Aurix.Domain.csproj");
        Assert.True(File.Exists(csproj));
        var xml = XDocument.Load(csproj);
        var paketler = xml.Descendants("PackageReference")
            .Select(e => (string?)e.Attribute("Include") ?? "")
            .ToList();
        Assert.DoesNotContain(paketler, p =>
            p.StartsWith("Npgsql", StringComparison.OrdinalIgnoreCase));

        var ihlaller = Directory.EnumerateFiles(
                Path.Combine(kok, "Aurix.Domain"), "*.cs", SearchOption.AllDirectories)
            .Where(f =>
            {
                var metin = File.ReadAllText(f);
                return metin.Contains("Npgsql", StringComparison.OrdinalIgnoreCase)
                       || metin.Contains("PostgresException", StringComparison.Ordinal);
            })
            .Select(Path.GetFileName)
            .ToList();
        Assert.True(ihlaller.Count == 0, "Domain Npgsql: " + string.Join(", ", ihlaller));
    }

    [Fact]
    public void Api_csproj_direct_Npgsql_PackageReference_yok()
    {
        // Api Npgsql'i Infrastructure üzerinden kullanır; doğrudan PackageReference olmamalı.
        var kok = BulRepoKok();
        var csproj = Path.Combine(kok, "Aurix.Api", "Aurix.Api.csproj");
        var xml = XDocument.Load(csproj);
        var paketler = xml.Descendants("PackageReference")
            .Select(e => (string?)e.Attribute("Include") ?? "")
            .ToList();
        Assert.DoesNotContain(paketler, p =>
            p.StartsWith("Npgsql", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void GlobalExceptionHandler_Npgsql_tipi_yakalamaz()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(kok, "Aurix.Api", "Middleware", "GlobalExceptionHandler.cs");
        var metin = File.ReadAllText(yol);
        Assert.DoesNotContain("Npgsql", metin, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("PostgresException", metin);
        Assert.Contains("AurixException", metin);
        Assert.Contains("Beklenmeyen bir hata oluştu", metin);
    }

    [Fact]
    public void Application_servisleri_ham_SQL_oturumu_cagirmaz()
    {
        var kok = BulRepoKok();
        var servisKlasoru = Path.Combine(kok, "Aurix.Application", "Services");
        if (!Directory.Exists(servisKlasoru))
        {
            return;
        }

        var ihlaller = Directory.EnumerateFiles(servisKlasoru, "*.cs", SearchOption.AllDirectories)
            .Where(f =>
            {
                var metin = File.ReadAllText(f);
                return metin.Contains(".SorgulaAsync<", StringComparison.Ordinal)
                       || metin.Contains(".SkalerAsync<", StringComparison.Ordinal)
                       || metin.Contains("KomutOlustur(", StringComparison.Ordinal);
            })
            .Select(Path.GetFileName)
            .ToList();
        Assert.True(ihlaller.Count == 0, "Application servis ham SQL: " + string.Join(", ", ihlaller));
    }

    [Fact]
    public void Infrastructure_csproj_Npgsql_paketi_var()
    {
        var kok = BulRepoKok();
        var csproj = Path.Combine(kok, "Aurix.Infrastructure", "Aurix.Infrastructure.csproj");
        var xml = XDocument.Load(csproj);
        var paketler = xml.Descendants("PackageReference")
            .Select(e => (string?)e.Attribute("Include") ?? "")
            .ToList();
        Assert.Contains(paketler, p => p.Equals("Npgsql", StringComparison.OrdinalIgnoreCase));
    }

    private static string BulRepoKok()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "Aurix.Application", "Aurix.Application.csproj")))
            {
                return dizin.FullName;
            }

            dizin = dizin.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
