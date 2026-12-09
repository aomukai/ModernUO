// SPDX-License-Identifier: GPL-3.0-or-later
using System;

namespace Server.Engines.Harvest;

// Raised exactly once after successful primary extraction, including a full backpack.
public static class ClassHarvestHooks
{
    public static Action<Mobile, HarvestDefinition, double, Type> Successful { get; set; }
}
