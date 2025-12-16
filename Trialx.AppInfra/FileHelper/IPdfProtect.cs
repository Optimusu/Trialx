namespace Trialx.AppInfra.FileHelper;

public interface IPdfProtect
{
    Task<byte[]> ApplyProtectionAsync(byte[] inputPdf);

    Task<byte[]> RemoveProtectionAsync(byte[] protectedPdf);
}