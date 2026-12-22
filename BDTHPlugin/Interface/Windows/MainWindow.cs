using System;
using System.Numerics;

using Dalamud.Interface.Components;
using Dalamud.Interface.Windowing;

using Dalamud.Bindings.ImGui;
using Dalamud.Bindings.ImGuizmo;

using BDTHPlugin.Interface.Components;

namespace BDTHPlugin.Interface.Windows
{
  public class MainWindow(Gizmo gizmo) : Window("Burning Down the House—Aurora##BDTH",
    ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoResize |
    ImGuiWindowFlags.AlwaysAutoResize)
  {
    private static PluginMemory Memory => Plugin.GetMemory();
    private static Configuration Configuration => Plugin.GetConfiguration();

    private static readonly Vector4 RedColor = new(1, 0, 0, 1);

    private readonly ItemControls _itemControls = new();

    public bool Reset;

    public override void PreDraw()
    {
      if (!Reset)
        return;
      Reset = false;
      ImGui.SetNextWindowPos(new Vector2(69, 69), ImGuiCond.Always);
    }

    public override unsafe void Draw()
    {
      ImGui.BeginGroup();

      var placeAnywhere = Configuration.PlaceAnywhere;
      if (ImGui.Checkbox("任意摆放", ref placeAnywhere))
      {
        // Set the place anywhere based on the checkbox state.
        PluginMemory.SetPlaceAnywhere(placeAnywhere);
        Configuration.PlaceAnywhere = placeAnywhere;
        Configuration.Save();
      }
      DrawTooltip("解除游戏引擎对家具摆放位置的限制。");

      ImGui.SameLine();

      // Checkbox is clicked, set the configuration and save.
      var useGizmo = Configuration.UseGizmo;
      if (ImGui.Checkbox("坐标轴", ref useGizmo))
      {
        Configuration.UseGizmo = useGizmo;
        Configuration.Save();
      }
      DrawTooltip("在选中的家具上显示坐标轴，可在游戏内沿三个轴移动家具。");

      ImGui.SameLine();

      // Checkbox is clicked, set the configuration and save.
      var doSnap = Configuration.DoSnap;
      if (ImGui.Checkbox("网格吸附", ref doSnap))
      {
        Configuration.DoSnap = doSnap;
        Configuration.Save();
      }
      DrawTooltip("按下方设置的拖动步长对坐标轴移动进行网格吸附。");

      ImGui.SameLine();
      if (ImGuiComponents.IconButton(1, gizmo.Mode == ImGuizmoMode.Local ? Dalamud.Interface.FontAwesomeIcon.ArrowsAlt : Dalamud.Interface.FontAwesomeIcon.Globe))
        gizmo.Mode = gizmo.Mode == ImGuizmoMode.Local ? ImGuizmoMode.World : ImGuizmoMode.Local;

      DrawTooltip(
      [
        $"模式：{(gizmo.Mode == ImGuizmoMode.Local ? "本地" : "世界")}",
        "在本地坐标与世界坐标之间切换坐标轴模式。"
      ]);

      ImGui.Separator();

      if (Memory.HousingStructure->Mode == HousingLayoutMode.None)
        DrawError("请进入装修模式后开始使用。");
      else if (PluginMemory.GamepadMode)
        DrawError("不支持手柄操作。");
      else if (Memory.HousingStructure->ActiveItem == null || Memory.HousingStructure->Mode != HousingLayoutMode.Rotate)
      {
        DrawError("请在旋转模式下选择一件家具。");
        ImGuiComponents.HelpMarker("已经按提示操作了吗？可以输入 /bdth debug 查看调试信息，并向开发者反馈问题。");
      }
      else
        _itemControls.Draw();

      ImGui.Separator();

      // Drag amount for the inputs.
      var drag = Configuration.Drag;
      if (ImGui.InputFloat("拖动步长", ref drag, 0.05f))
      {
        drag = Math.Min(Math.Max(0.001f, drag), 10f);
        Configuration.Drag = drag;
        Configuration.Save();
      }
      DrawTooltip("设置拖动控件时数值的变动量，同时影响坐标轴的网格吸附。");

      var dummyHousingGoods = AtkManager.HousingGoods != null && AtkManager.HousingGoods.IsVisible;
      var dummyInventory = AtkManager.InventoryVisible;

      if (ImGui.Checkbox("显示游戏内家具列表", ref dummyHousingGoods))
      {
        AtkManager.ShowFurnishingList(dummyHousingGoods);

        Configuration.DisplayFurnishingList = dummyHousingGoods;
        Configuration.Save();
      }
      ImGui.SameLine();

      if (ImGui.Checkbox("显示背包窗口", ref dummyInventory))
      {
        AtkManager.ShowInventory(dummyInventory);

        Configuration.DisplayInventory = dummyInventory;
        Configuration.Save();
      }

      if (ImGui.Button("打开家具列表"))
        Plugin.CommandManager.ProcessCommand("/bdth list");
      DrawTooltip(
      [
        "打开家具列表，可按距离排序并点击选择家具。",
        "注意：目前不支持在室外使用！"
      ]);

      var autoVisible = Configuration.AutoVisible;
      if (ImGui.Checkbox("自动打开面板", ref autoVisible))
      {
        Configuration.AutoVisible = autoVisible;
        Configuration.Save();
      }

      ImGui.EndGroup();
    }

    private static void DrawTooltip(string[] text)
    {
      if (ImGui.IsItemHovered())
      {
        ImGui.BeginTooltip();
        foreach (var t in text)
          ImGui.Text(t);
        ImGui.EndTooltip();
      }
    }

    private static void DrawTooltip(string text)
    {
      DrawTooltip([text]);
    }

    private static void DrawError(string text)
    {
      ImGui.PushStyleColor(ImGuiCol.Text, RedColor);
      ImGui.Text(text);
      ImGui.PopStyleColor();
    }
  }
}
