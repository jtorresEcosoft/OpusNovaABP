using Volo.Abp.Settings;

namespace OpusNova.Settings;

public class OpusNovaSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(OpusNovaSettings.MySetting1));
    }
}
