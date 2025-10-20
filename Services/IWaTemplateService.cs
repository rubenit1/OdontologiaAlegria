public interface IWaTemplateService
{
    Task<string> BuildWaLinkAsync(string telefonoE164, string plantillaClave, IDictionary<string, string> data);

}
