using Avalonia;
using Avalonia.Controls.Primitives;

namespace Baksteen.Avalonia.Controls.Fluent;

public partial class SpinnerControl : TemplatedControl
{
    [GeneratedStyledProperty(DefaultValue = 50.0)]
    public partial double SpinnerThickness { get; set; }
}