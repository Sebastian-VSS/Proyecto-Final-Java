using System.Text;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Services.Settings;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Pruebas de integración con el sistema de archivos: lectura y escritura de <c>appsettings.json</c>.
/// </summary>
[Trait("Category", "Integration")]
public sealed class SettingsFileIntegrationTests : IDisposable
{
    /// <summary>Carpeta temporal exclusiva de cada prueba.</summary>
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "taller_tests_" + Guid.NewGuid().ToString("N"));

    /// <summary>Ruta del appsettings.json dentro de la carpeta temporal.</summary>
    private string SettingsPath => Path.Combine(_directory, JsonSettingsService.DefaultFileName);

    /// <summary>Borra la carpeta temporal al terminar la prueba.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    /// <summary>Si el archivo no existe, se crea con los valores predeterminados.</summary>
    [Fact]
    public void Load_MissingFile_CreatesItWithDefaults()
    {
        JsonSettingsService service = new(SettingsPath);

        AppSettings settings = service.Load();

        Assert.True(File.Exists(SettingsPath));
        Assert.Equal(0.16m, settings.TaxRate);
        Assert.Null(service.LastLoadError);
    }

    /// <summary>Guardar y volver a leer conserva todos los valores y dispara el evento SettingsChanged.</summary>
    [Fact]
    public void Save_ThenLoad_RoundTripsAllValues_AndRaisesEvent()
    {
        JsonSettingsService service = new(SettingsPath);
        service.Load();
        AppSettings? notified = null;
        service.SettingsChanged += (_, e) => notified = e.Settings;
        AppSettings edited = service.Current.Clone();
        edited.BusinessName = "Taller Ñandú & Hijos";
        edited.TaxRate = 0.08m;
        edited.ClosingTime = new TimeOnly(20, 30);
        edited.DefaultLanguage = "en";
        edited.Pricing.VolumeDiscountTiers = [new(3, 0.04m)];

        service.Save(edited);
        AppSettings reloaded = new JsonSettingsService(SettingsPath).Load();

        Assert.NotNull(notified);
        Assert.Equal("Taller Ñandú & Hijos", reloaded.BusinessName);
        Assert.Equal(0.08m, reloaded.TaxRate);
        Assert.Equal(new TimeOnly(20, 30), reloaded.ClosingTime);
        Assert.Equal("en", reloaded.DefaultLanguage);
        Assert.Equal(new Domain.ValueObjects.VolumeDiscountTier(3, 0.04m), Assert.Single(reloaded.Pricing.VolumeDiscountTiers));
        Assert.Contains("Ñandú", File.ReadAllText(SettingsPath, Encoding.UTF8)); // Acentos legibles en el JSON.
    }

    /// <summary>Un archivo dañado se respalda y se usan los valores predeterminados.</summary>
    [Fact]
    public void Load_CorruptFile_BacksItUpAndUsesDefaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsPath, "{ \"TaxRate\": esto no es json ");
        JsonSettingsService service = new(SettingsPath);

        AppSettings settings = service.Load();

        Assert.NotNull(service.LastLoadError);
        Assert.True(File.Exists(SettingsPath + ".bak"));
        Assert.Equal(new AppSettings().TaxRate, settings.TaxRate);
    }

    /// <summary>Una configuración inválida no se guarda y el archivo queda intacto.</summary>
    [Fact]
    public void Save_InvalidSettings_ThrowsAndKeepsFileUntouched()
    {
        JsonSettingsService service = new(SettingsPath);
        service.Load();
        string original = File.ReadAllText(SettingsPath);
        AppSettings invalid = service.Current.Clone();
        invalid.TaxRate = -1;

        Assert.Throws<BusinessValidationException>(() => service.Save(invalid));
        Assert.Equal(original, File.ReadAllText(SettingsPath));
    }
}
