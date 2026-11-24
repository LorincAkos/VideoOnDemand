using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum WatchState
    {
        None = 0,
        PlanToWatch = 1,
        Watching = 2,
        Completed = 3,
    }
}
