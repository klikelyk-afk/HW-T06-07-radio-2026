using System;
using System.Collections.Generic;
using System.Text;

namespace RadioPlaybackLibrary;

public class RadioPlaybackFactory
{
    public IRadioPlayback GetInstance() => new RadioPlayback();
}
