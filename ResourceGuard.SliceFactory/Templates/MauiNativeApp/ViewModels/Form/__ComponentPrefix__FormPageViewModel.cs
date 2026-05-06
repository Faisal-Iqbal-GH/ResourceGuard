using ResourceGuard.ClientShared.Features.__moduleNamespace__;
using ResourceGuard.MauiShared;
using ResourceGuard.ServiceContracts.Features.__moduleNamespace__;

namespace ResourceGuard.MauiNativeApp.ViewModels.__moduleNamespace__;

public partial class __ComponentPrefix__FormPageViewModel : FormBaseMaui<__ComponentPrefix__FormViewModel, __ComponentPrefix__FormBusinessModel, I__ComponentPrefix__FormDataService>
{
    public __ComponentPrefix__FormPageViewModel(IServiceScopeFactory scopeFactory) : base(scopeFactory)
    {
        Title = "__ComponentPrefix__ Details";
    }
}