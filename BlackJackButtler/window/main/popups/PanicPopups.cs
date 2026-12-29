using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

public partial class BlackJackButtlerWindow
{
    internal void TriggerPanicStage1() => _panicConfirmStage = 1;

    private void DrawPanicPopups()
    {
        if (!IsRecognitionActive)
        {
            _panicConfirmStage = 0;
            return;
        }

        bool panicOpen1 = _panicConfirmStage == 1;
        if (Dialog.Begin("Stop round###panic_confirm_1_v2", ref panicOpen1))
        {
            ImGui.TextUnformatted("Are you sure?");
            ImGui.TextUnformatted("This will stop this round and jump back to the round start.");
            ImGui.Spacing();
            if (ImGui.Button("Yes##v2_panic1_yes"))
            {
                _panicConfirmStage = 2;
            }
            ImGui.SameLine();
            if (ImGui.Button("No##v2_panic1_no"))
            {
                _panicConfirmStage = 0;
            }
            ImGui.End();
        }
        else if (_panicConfirmStage == 1)
            _panicConfirmStage = 0;

        bool panicOpen2 = _panicConfirmStage == 2;
        if (Dialog.Begin("Confirm stop###panic_confirm_2_v2", ref panicOpen2))
        {
            ImGui.TextColored(new Vector4(1, 0.3f, 0.3f, 1), "Are you REALLY sure?");
            ImGui.TextUnformatted("This is only a rescue option if the round is stuck.");
            ImGui.Spacing();
            if (ImGui.Button("Yes, PANIC##v2_panic2_yes"))
            {
                ExecutePanic();
                _panicConfirmStage = 0;
            }
            ImGui.SameLine();
            if (ImGui.Button("No##v2_panic2_no"))
            {
                _panicConfirmStage = 0;
            }
            ImGui.End();
        }
        else if (_panicConfirmStage == 2)
            _panicConfirmStage = 0;
    }
}
