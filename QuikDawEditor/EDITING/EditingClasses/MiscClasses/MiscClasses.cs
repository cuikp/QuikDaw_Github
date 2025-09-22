using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace QuikDawEditor.MiscClasses;

public class MidiDevice
{
    public string DeviceName { get; set; }
    public string Manufacturer { get; set; }
}

public class WaveBitmapSource
{
    public List<BitmapSource> waveBmSources = new List<BitmapSource>();
    public string sourceFileDirName;
    public double sourceFileLengthMs;

}

public class IntPair
{
    public int int1 { get; set; }
    public int int2 { get; set; }
}



