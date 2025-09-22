using System.Windows.Media.Imaging;

namespace QuikDawEditor.EditingClasses;

public class ClipUnitBackground
{  //DUMMY CLASS FOR ITEMSCONTROL

    public ClipUnitBackground() { }

}


public class ClipBackgroundSource
{
    public ClipBackgroundSource(BitmapSource bsource)   {   this.bSource = bsource; }

    public BitmapSource bSource { get; set; }
}