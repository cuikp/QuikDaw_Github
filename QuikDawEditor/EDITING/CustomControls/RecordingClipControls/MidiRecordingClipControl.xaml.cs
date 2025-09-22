using System.Windows.Controls;
using static QuikDawEditor.EDITING.MiscMethods;

namespace QuikDawEditor;

public partial class MidiRecordingClipControl : UserControl
{
    public string RelRes() { ReleaseResources(); return "Resources released"; }

    public MidiRecordingClipControl() {   InitializeComponent(); }



}
