using Dalamud.Interface.Windowing;

using Dalamud.Bindings.ImGui;

namespace BDTHPlugin.Interface.Windows
{
  public class DebugWindow : Window
  {
    private static PluginMemory Memory => Plugin.GetMemory();

    public DebugWindow() : base("BDTH 调试##BDTHDebug")
    {

    }

    public unsafe override void Draw()
    {
      ImGui.Text($"手柄模式：{PluginMemory.GamepadMode}");
      ImGui.Text($"可编辑家具：{Memory.CanEditItem()}");
      ImGui.Text($"装修界面已打开：{Memory.IsHousingOpen()}");
      ImGui.Separator();
      ImGui.Text($"布局世界：{(ulong)Memory.Layout:X}");
      ImGui.Text($"房屋结构：{(ulong)Memory.HousingStructure:X}");
      ImGui.Text($"模式：{Memory.HousingStructure->Mode}");
      ImGui.Text($"状态：{Memory.HousingStructure->State}");
      ImGui.Text($"状态2：{Memory.HousingStructure->State2}");
      ImGui.Text($"当前家具：{(ulong)Memory.HousingStructure->ActiveItem:X}");
      ImGui.Text($"悬停家具：{(ulong)Memory.HousingStructure->HoverItem:X}");
      ImGui.Text($"旋转中：{Memory.HousingStructure->Rotating}");
      ImGui.Separator();
      ImGui.Text($"房屋模块：{(ulong)Memory.HousingModule:X}");
      ImGui.Text($"当前区域：{(ulong)Memory.HousingModule->CurrentTerritory:X}");
      ImGui.Text($"室外区域：{(ulong)Memory.HousingModule->OutdoorTerritory:X}");
      ImGui.Text($"室内区域：{(ulong)Memory.HousingModule->IndoorTerritory:X}");
      var active = Memory.HousingStructure->ActiveItem;
      if (active != null)
      {
        ImGui.Separator();
        var pos = Memory.HousingStructure->ActiveItem->Transform.Translation;
        ImGui.Text($"位置：{pos.X}, {pos.Y}, {pos.Z}");
      }
    }
  }
}
