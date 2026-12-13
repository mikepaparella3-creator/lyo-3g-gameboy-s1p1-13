using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class HungerManager : VitalNeedsManager
{
    protected override IEnumerator Start()
    {
        bar = BarsManager.Instance.HungerBar;
        yield return base.Start();
    }
}
