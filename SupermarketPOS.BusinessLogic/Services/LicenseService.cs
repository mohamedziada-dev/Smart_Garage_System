using System.Security.Cryptography;
using System.Text;

namespace SupermarketPOS.BusinessLogic.Services;

public interface ILicenseService
{
    string GetHardwareId();
    string GenerateLicenseKey(string hardwareId);
    bool ValidateLicense(string hardwareId, string licenseKey);
    bool IsLicenseValid();
}

public class LicenseService : ILicenseService
{
    private const string DemoMode = "DEMO";

    public string GetHardwareId()
    {
        try
        {
            // Get Windows installation ID as fallback
            var volumeSerial = GetVolumeSerial("C:\\");
            return volumeSerial.ToUpper();
        }
        catch
        {
            // Fallback to demo mode if we can't get hardware info
            return DemoMode;
        }
    }

    public string GenerateLicenseKey(string hardwareId)
    {
        var key = $"{hardwareId}-{DateTime.Now:yyyyMMdd}";
        var hash = GenerateHash(key);
        return hash.Substring(0, 24).ToUpper();
    }

    public bool ValidateLicense(string hardwareId, string licenseKey)
    {
        if (licenseKey == DemoMode)
            return true;

        var expectedKey = GenerateLicenseKey(hardwareId);
        return licenseKey == expectedKey;
    }

    public bool IsLicenseValid()
    {
        var hardwareId = GetHardwareId();
        // In MVP, always return true for demo mode
        return hardwareId == DemoMode || !string.IsNullOrEmpty(hardwareId);
    }

    private string GenerateHash(string input)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private string GetVolumeSerial(string driveLetter)
    {
        try
        {
            var driveInfo = new DriveInfo(driveLetter);
            // Return SerialNumber if available, otherwise create a hash from volume label
            if (driveInfo.VolumeLabel != null)
            {
                return GenerateHash(driveInfo.VolumeLabel).Substring(0, 16);
            }
            return "DEFAULT-HARDWARE-ID";
        }
        catch
        {
            return "DEFAULT-HARDWARE-ID";
        }
    }
}
