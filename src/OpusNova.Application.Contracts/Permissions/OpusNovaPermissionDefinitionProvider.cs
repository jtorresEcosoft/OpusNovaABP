using OpusNova.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace OpusNova.Permissions;

public class OpusNovaPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(OpusNovaPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(OpusNovaPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(OpusNovaPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(OpusNovaPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(OpusNovaPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(OpusNovaPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<OpusNovaResource>(name);
    }
}
