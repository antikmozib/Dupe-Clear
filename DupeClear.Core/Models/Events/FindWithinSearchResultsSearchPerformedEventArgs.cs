// Copyright (C) 2017-2025 Antik Mozib. All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DupeClear.Core.Models.Events;
public class FindWithinSearchResultsSearchPerformedEventArgs : EventArgs
{
    public bool MatchFound { get; }

    public FindWithinSearchResultsSearchPerformedEventArgs(bool matchFound)
    {
        MatchFound = matchFound;
    }
}
