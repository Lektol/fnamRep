using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MangleBehavior : Animatronics1Behavior
{
    protected override void Start()
    {
        switch (SystemGame.Night)
        {
            case 2:
                min_sec -= 20;
                max_sec -= 30;
                GoAwayScaleOfAggression -= 5;
                break;
            case 3:
                min_sec -= 30;
                max_sec -= 40;
                GoAwayScaleOfAggression -= 5;
                break;
            case 4:
                min_sec -= 45;
                max_sec -= 55;
                GoAwayScaleOfAggression -= 25;
                scaleOfAggression -= 5;
                break;
            case 5:
                min_sec -= 35;
                max_sec -= 55;
                GoAwayScaleOfAggression -= 35;
                scaleOfAggression -= 10;
                break;
        }
        base.Start();
    }

    // Update is called once per frame
    protected override int IndexForBreakingCamera()
    {
        switch (currentPoint)
        {
            case 0:
                return 2;
            case 1:
                return 2;
            case 2:
                return 0;
            case 3:
                return 0;
        }
        return 1;
    }
}
