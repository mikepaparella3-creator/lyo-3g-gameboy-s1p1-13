using System.Collections;
using UnityEngine;

public class ThirstManager : VitalNeedsManager
{
    protected override IEnumerator Start()
    {
        bar = BarsManager.Instance.ThirstBar;
        yield return base.Start();
    }
}
