using UnityEngine;
using AirframeAPI.Registration;
using AirframeAPI.Features;


using MelonLoader;

[assembly: AirframeModTags(typeof(ShrimpleSpeedometerFix.Main), ModTags.IsLocalClientOnly)]
[assembly: MelonInfo(typeof(ShrimpleSpeedometerFix.Main), ShrimpleSpeedometerFix.BuildInfo.Name, ShrimpleSpeedometerFix.BuildInfo.Verison, ShrimpleSpeedometerFix.BuildInfo.Author)]

namespace ShrimpleSpeedometerFix;

public class Main : MelonMod
{

}

